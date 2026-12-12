"""Sync only a complete public GitHub release. Without --publish, check the sites read-only."""
import argparse
import hashlib
import json
import os
import re
from concurrent.futures import ThreadPoolExecutor
from urllib.request import HTTPRedirectHandler, Request, build_opener, urlopen

REPO = "https://github.com/nks-hub/textida"
PRODUCT = "https://textida.nks-hub.cz"
HUB = "https://nks-hub.cz"
SITES = {PRODUCT: "TEXTIDA_RELEASE_KEY", HUB: "NKS_HUB_RELEASE_KEY"}


class NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, *args):
        return None


def latest_release():
    request = Request("https://api.github.com/repos/nks-hub/textida/releases/latest")
    if os.getenv("GH_TOKEN"):
        request.add_unredirected_header("Authorization", "Bearer " + os.environ["GH_TOKEN"])
    with build_opener(NoRedirect).open(request, timeout=20) as response:
        return json.load(response)


def available(url):
    with urlopen(Request(url, method="HEAD"), timeout=30) as response:
        if response.status != 200:
            raise ValueError(f"Package unavailable at {url}")


def packages(release):
    tag = release["tag_name"]
    if release["draft"] or release["prerelease"] or not re.fullmatch(r"v(?:0|[1-9]\d{0,5})(?:\.(?:0|[1-9]\d{0,5})){2}", tag, re.ASCII):
        raise ValueError("Expected a published release with a vMAJOR.MINOR.PATCH tag")
    version = tag[1:]
    names = {
        f"TextidaSetup-{version}-win-x64.exe", f"Textida-{version}-win-x64.zip",
        f"textida_{version}_amd64.deb", f"textida_{version}_arm64.deb",
        f"Textida-{version}-linux-x64.tar.gz", f"Textida-{version}-linux-arm64.tar.gz",
        f"Textida-{version}-osx-x64.dmg", f"Textida-{version}-osx-arm64.dmg",
        f"Textida-{version}-osx-x64.zip", f"Textida-{version}-osx-arm64.zip",
    }
    prefix = f"{REPO}/releases/download/{tag}/"
    assets = {asset["name"]: asset for asset in release["assets"]}
    for name in sorted(names | {"SHA256SUMS.txt", "feed.json"}):
        asset = assets.get(name)
        if (not asset or asset["state"] != "uploaded" or asset["size"] <= 0
                or asset["browser_download_url"] != prefix + name):
            raise ValueError(f"Missing or incomplete release asset: {name}")
    with urlopen(prefix + "SHA256SUMS.txt", timeout=20) as response:
        data = response.read(65536)
    if assets["SHA256SUMS.txt"]["digest"] != "sha256:" + hashlib.sha256(data).hexdigest():
        raise ValueError("The checksum file differs from the GitHub asset")
    expected = {}
    for line in data.decode().splitlines():
        digest, name = line.split()
        if not re.fullmatch("[0-9a-f]{64}", digest) or name in expected:
            raise ValueError("Invalid or duplicate checksum")
        expected[name] = "sha256:" + digest
    for name in sorted(names | {"feed.json"}):
        if name not in expected or expected[name] != assets[name]["digest"]:
            raise ValueError(f"Checksum mismatch: {name}")
    with ThreadPoolExecutor(4) as pool:
        list(pool.map(available, [prefix + name for name in sorted(names)]))
    print(f"{tag}: all ten packages are public and the checksums match GitHub")
    return version, {prefix + name for name in names | {"SHA256SUMS.txt"}}


def publish(version):
    keys = {site: os.environ[key] for site, key in SITES.items()}
    if not all(keys.values()):
        raise ValueError("Missing website release credentials")
    for site, key in keys.items():
        request = Request(site + "/api/v1/settings/textida/release",
                          data=json.dumps({"version": version}).encode(), method="PUT",
                          headers={"Content-Type": "application/json"})
        request.add_unredirected_header("X-Api-Key", key)
        with build_opener(NoRedirect).open(request, timeout=20) as response:
            result = json.load(response)
        if result["status"] != "ok" or result["data"]["version"] != version:
            raise ValueError(f"{site} did not confirm {version}")
        print(f"{site} confirmed {version}")


def check(url, fragments):
    with urlopen(Request(url, headers={"Cache-Control": "no-cache"}), timeout=20) as response:
        html = response.read().decode()
        if response.url != url or "[[version]]" in html or not all(item in html for item in fragments):
            raise ValueError(f"Check the release links on {url}")
    print(f"Verified {url}")


def verify(version, downloads):
    release = f'{REPO}/releases/tag/v{version}'
    for lang in ("", "/en"):
        home = PRODUCT + lang + "/"
        check(home, [release, f'"softwareVersion":"{version}"'])
        check(home + "wiki/download", [f'href="{url}"' for url in downloads] +
              [f"sudo apt install ./textida_{version}_{arch}.deb" for arch in ("amd64", "arm64")])
        check(HUB + lang + "/reference/repo-textida",
              [release, home + "wiki/download", home + "wiki/plugin-development"])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--publish", action="store_true")
    args = parser.parse_args()
    version, downloads = packages(latest_release())
    if args.publish:
        publish(version)
    verify(version, downloads)
