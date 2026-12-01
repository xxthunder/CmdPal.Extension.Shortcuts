# Changelog

## [1.1.0](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/compare/v1.0.0...v1.1.0) (2026-11-30)


### Features

* **catalog:** the title shows the file's extension (CPS-016) ([a88f445](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/a88f445f924ddee1e416f066301660767fb31f8d))
* **launch:** a failed .bat or .cmd keeps its window open, naming the exit code (CPS-022) ([87ef4ce](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/87ef4cec3f3c2abcfcf16549b594d68c59681b0e))
* **launch:** a failed .ps1 keeps its window open, naming the exit code (CPS-022) ([7020200](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/7020200a561146d1fb1e51944a965109a72f75ca))
* **release:** script attaches the Store-signed bundle to the release (CPS-019) ([c0fc07a](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/c0fc07af485f637a1d3365001fa57f0ebf970de4))
* **scoop:** publish the manifest into the bucket xxthunder-scoop-apps (CPS-019) ([b1c5788](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/b1c57888d963c37a50d79aad30a77e64ca734300))
* **scoop:** the repository is a scoop bucket for the Store-signed bundle (CPS-019) ([dc6b7a8](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/dc6b7a8586465f204fc98eaf9caf162eeb1830ed))
* **uat:** uat.ps1 swaps the installed release for the build and back, keeping the settings (CPS-023) ([4dc414b](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/4dc414b79f464b7ddc66ab2599ebc06a2cca7c21))


### Bug Fixes

* **release:** hand komac gh's token, check its preconditions (CPS-019) ([3553e3d](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/3553e3db6c7ae416cb0e6eafcf8b40ad30ea001e))

## [1.0.0](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/compare/v0.0.1...v1.0.0) (2026-11-18)


### Features

* **assets:** the Store's icon set and the Gallery icon (CPS-010) ([0d626de](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/0d626de09338e0011563094ac557d79631562dec))
* **build:** bundle x64 and ARM64 for the Store (CPS-010) ([286ebfc](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/286ebfc3d813f6ce64040d5672b27512ec75d55f))
* **build:** one build script for gate, CI and the author (CPS-013) ([1b45025](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/1b45025b2f46b53eb440c63b8c57c1150dfd16ed))
* **catalog:** a catalog watcher reports changed folders (CPS-002d) ([9291388](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/92913881336c75b80b4e6b9fb6484f7b82a8bcba))
* **catalog:** a debouncer runs once after a quiet time (CPS-002d) ([bd27b2d](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/bd27b2d26ff8d04a38d9449915f762f3fff52f0f))
* **catalog:** a script's earlier arguments are kept, newest first (CPS-012) ([9bc398d](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/9bc398dcc1583ce2591b6384af0324390c2eb21f))
* **catalog:** build the catalogue from patterns and extensions (CPF-002a) ([0eecee2](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/0eecee22b7a0c5c9e5172184ac27858db5f5a1ad))
* **catalog:** example scripts and when they are offered (CPS-011) ([731ad64](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/731ad64275cc87d50d77a1b52fd7a85b8e9dab5a))
* **catalog:** parse folder patterns; gate and CI run the tests (CPF-002a) ([0af24bc](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/0af24bc890fc6afb55b0a2e1a1f993817fd2cd0b))
* **catalog:** parse the settings texts (CPF-002c) ([3e10a7c](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/3e10a7c5d47e5e4cab906cb658b922c646cdfd5d))
* **catalog:** skip folders whose names start with a dot below a pattern root (CPS-006) ([252391d](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/252391d73a3171c5420e0734e6df86c6d0be8951))
* **catalog:** the library describes how a .ps1, .bat or .cmd runs (CPS-009) ([6054123](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/60541236078db1d49dc533a942744d9dd866f69e))
* **cli:** list the catalogue from the command line (CPF-003) ([3909686](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/39096861915679486b752e1a2c60cac0d30405f6))
* **extension:** a script takes arguments from the main search (CPS-009) ([c027c68](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/c027c6889ca47e7795c8fc85599d35bfd699e426))
* **extension:** a settings command is always listed (CPS-011) ([7f94290](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/7f94290194f3037f166a82c82c75695552a57acd))
* **extension:** an empty catalogue explains itself and offers examples (CPS-011) ([97430da](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/97430da5dd03261f20c6bbfc73fc368a3666bec6))
* **extension:** catalogued files as top-level commands (CPF-002b) ([d8ad056](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/d8ad056da3c956ece720d6e3adacd9b97e471009))
* **extension:** Ctrl+Enter offers a script's earlier arguments (CPS-012) ([aabc3a9](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/aabc3a9a3ad6fbde178c5517b397392849db687b))
* **extension:** folders and file types are settings (CPF-002c) ([82c5c09](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/82c5c093bf34492526a47deab0723065514bf2b5))
* **extension:** ship the shortcuts logo as provider icon and package logos (CPS-005) ([8944982](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/89449824d6629fa2adc13b7f3980e797da666a93))
* **extension:** the catalogue follows its folders without a restart (CPS-002d) ([829f626](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/829f6265d9ee192cd1a8805283bc683c1ca09da7))
* **extension:** write shell links through source-generated COM (CPS-011) ([2e8932c](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/2e8932cb8c2e86f774811b16778bfbd34f742e01))
* **package:** the reserved Store identity; versions from release-please (CPS-010) ([555bc6c](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/555bc6c19427e5e933064d0802808602a0758636))
* **tools:** render the package logos from one source (CPS-005) ([a597869](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/a59786947f92aa050110c61b335d2ed169714b1b))
* **uat:** uat.ps1 deploys the checkout; README names build.cs and uat.ps1 (CPS-013) ([53161f2](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/53161f2a120c1b2f773d03f4b5d3ff384b2d172f))


### Bug Fixes

* **catalog:** the library holds on Windows (CPF-002b) ([41ebd59](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/commit/41ebd594f27c1a6f0a91c948f2e3edffa8838c38))
