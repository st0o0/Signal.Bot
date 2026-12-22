# Changelog

## [0.2.0](https://github.com/st0o0/Signal.Bot/compare/v0.1.1...v0.2.0) (2026-12-22)


### ⚠ BREAKING CHANGES

* require the target message timestamp instead of defaulting to now, add typed expanded group requests and drop leading slashes from request routes
* throw request exceptions instead of returning null, send query parameters in the url, return no value from bodiless endpoints, keep route values out of request bodies, write timestamps as numbers and make the json serializer context internal
* add new Signal message types for stories, polls, contacts, edits, and payments
* rename TargetAuthorUuid to TargetAuthorId and use GroupInfoType enum

### Features

* add global.json with SDK roll-forward and MTP runner ([831fa64](https://github.com/st0o0/Signal.Bot/commit/831fa6419f34314fccfeb25e21bfbf4165c222f2))
* add integration tests for account, contact, device, group, health, and poll extensions ([9569e22](https://github.com/st0o0/Signal.Bot/commit/9569e222e5e158ff716b46f6b6c541966a6d1a42))
* add missing API endpoints for health, devices, trust mode, pins and avatars ([2caf467](https://github.com/st0o0/Signal.Bot/commit/2caf467876d28df1c49422adecb35f8407dc780b))
* add missing fields to Device, Group and Acknowledged types ([6bfd94b](https://github.com/st0o0/Signal.Bot/commit/6bfd94b81df7d39ccd1e095313d93f27a958e8d2))
* add new Signal message types for stories, polls, contacts, edits, and payments ([534494c](https://github.com/st0o0/Signal.Bot/commit/534494c52a5128f3e207f7ed815a73579ef4020e))
* add serialization tests for new message types ([04b8742](https://github.com/st0o0/Signal.Bot/commit/04b8742aea92b28d2c84c9514500e18cef56b3c4))
* add slopwatch claude code hook for real-time analysis ([a87e2ec](https://github.com/st0o0/Signal.Bot/commit/a87e2ec1cacd58e8aa213d0d73bb4c2557e03a63))
* **ci:** add AOT verification via ci-setup and ci-post-build hooks ([e0edac4](https://github.com/st0o0/Signal.Bot/commit/e0edac442b2da445852da0adc22b9f7f3d0df0cd))
* Configure custom domain for documentation ([401c4ea](https://github.com/st0o0/Signal.Bot/commit/401c4eae832c07904d6f8897374de0727fc90466))
* decouple release-please from build workflow ([4563b3b](https://github.com/st0o0/Signal.Bot/commit/4563b3b0b8c986bdf39e62cc548831d2c171bd8e))
* extend docker preset for base image digest pinning + automerge ([e9415cc](https://github.com/st0o0/Signal.Bot/commit/e9415cc24784b5e985e0c7384e26628eee8ff6a3))
* integrate slopwatch analysis with proper error handling ([a462bdd](https://github.com/st0o0/Signal.Bot/commit/a462bdd27ad4ede60857cd6db82ca5a7b09dcc06))
* Refactor project setup and dependencies ([e6a1620](https://github.com/st0o0/Signal.Bot/commit/e6a162088babf68816299f74531f037254196b7c))
* Remove outdated test timeouts ([00585a5](https://github.com/st0o0/Signal.Bot/commit/00585a51a62054c58beed68dc4a0e9aa54f00a49))
* **security:** add push trigger for source scan on main ([0ad41bb](https://github.com/st0o0/Signal.Bot/commit/0ad41bb38fb492556f565221aa021a4aff0905f2))


### Bug Fixes

* correct HTTP method in RemoteDelete test and fix disposal order in SignalBotReceiver ([cee0869](https://github.com/st0o0/Signal.Bot/commit/cee08695319f20a12a00a489a1692944171967fe))
* correct HTTP methods for RemoteDelete, UpdateProfile and Unregister ([6cd52ab](https://github.com/st0o0/Signal.Bot/commit/6cd52ab4dfb72dde84516fa15ea075cb72c6d097))
* deploy docs only on release, not on every push to main ([47fb912](https://github.com/st0o0/Signal.Bot/commit/47fb912026be871583e7f560dac82afd4d262cd4))
* **deps:** pin Microsoft.Bcl.Cryptography to 10.0.16 in the integration tests to resolve GHSA-jhxf-6qff-p2jg ([66ac249](https://github.com/st0o0/Signal.Bot/commit/66ac249757e21c2e34b72ad0df16efad5b5a7fc1))
* **deps:** require WebSocket.Rx 0.1.11, brings trim-clean RecyclableMemoryStream 4.x ([cd1f1f5](https://github.com/st0o0/Signal.Bot/commit/cd1f1f526f192f1cb7ca5d1ed19fc1a18d814c1f))
* **example:** use Serilog 4.4.0, 4.3.0 produces trim warnings under Native AOT ([43edfc6](https://github.com/st0o0/Signal.Bot/commit/43edfc6780d641e757d2ae74ee3113683d81d9b8))
* grant pull-requests/issues write permission to labeler and label-sync callers ([101bfc9](https://github.com/st0o0/Signal.Bot/commit/101bfc9997c5569868a05119393bee4cec2c703b))
* keep Microsoft.DotNet.ILCompiler and Microsoft.NET.ILLink.Tasks out of the package dependencies ([cc60600](https://github.com/st0o0/Signal.Bot/commit/cc606003b54f69735fe73aea1b24e1e96db231a3))
* remove pull_request trigger from CodeQL ([ad7be2f](https://github.com/st0o0/Signal.Bot/commit/ad7be2f7d23ab7580776d1cf9e1b03394350ac68))
* require the target message timestamp instead of defaulting to now, add typed expanded group requests and drop leading slashes from request routes ([5cd70d1](https://github.com/st0o0/Signal.Bot/commit/5cd70d1a8a7ba07cae990e080d0437a4e831f0f9))
* resolve whitespace formatting and code style errors (IDE0011, IDE0028) ([defe513](https://github.com/st0o0/Signal.Bot/commit/defe5133d6bba168d51232b45ee268905fd47926))
* resolve whitespace formatting violations ([c5a09d4](https://github.com/st0o0/Signal.Bot/commit/c5a09d4c0d93a9c2109dbe7fecba79def1c19c9e))
* **security:** add packages:read permission for reusable workflow compatibility ([4f1054c](https://github.com/st0o0/Signal.Bot/commit/4f1054c78c952b02d7ca3c1617546ae24ca8b4a3))
* **security:** add trivy.yaml to path triggers in security workflow ([3470c54](https://github.com/st0o0/Signal.Bot/commit/3470c5459ea11a3f53898c11e0e1b534e4bc932a))
* throw request exceptions instead of returning null, send query parameters in the url, return no value from bodiless endpoints, keep route values out of request bodies, write timestamps as numbers and make the json serializer context internal ([17d68f9](https://github.com/st0o0/Signal.Bot/commit/17d68f9b107091fc1f88305b16564af4e76d74ad))
* update release-please manifest to current version 0.1.0 ([dbae2b2](https://github.com/st0o0/Signal.Bot/commit/dbae2b205c122bc2aa42e439014bbdb5c70cd286))
* use CLAUDE_PROJECT_DIR in slopwatch hook for correct working directory ([439c20e](https://github.com/st0o0/Signal.Bot/commit/439c20ea9512f0d14bb904914277212800eaa49c))
* use pnpm renovate preset instead of npm ([63b7e46](https://github.com/st0o0/Signal.Bot/commit/63b7e4669f23f7bfe905176d7acefeed9ed1ee2e))
* use softprops/action-gh-release for nupkg upload ([1a20c96](https://github.com/st0o0/Signal.Bot/commit/1a20c96c99af1fa0b2c33a9da053168e8ba0fd60))


### Documentation

* Add AGENTS.md and CLAUDE.md ([97cf0e3](https://github.com/st0o0/Signal.Bot/commit/97cf0e3345e40913a1199afbf4336595b9d1628b))
* align README badges ([afb5957](https://github.com/st0o0/Signal.Bot/commit/afb5957ab70d5cd116f79df770c4740758cb9499))
* clarify that ci.yml calls the shared CI workflows ([d074581](https://github.com/st0o0/Signal.Bot/commit/d0745818cf30be4cc4d66b6637caa77de9cd43a9))
* extend test conventions with xUnit best practices ([c74d9f3](https://github.com/st0o0/Signal.Bot/commit/c74d9f3556b26b36d821457af0949b54796434cd))
* split agent instructions into path-scoped rules and fix the test command ([b9a6023](https://github.com/st0o0/Signal.Bot/commit/b9a6023b26451e24f814cc1322bf5dac479b30de))


### Refactoring

* Improve test assertion clarity ([98074ee](https://github.com/st0o0/Signal.Bot/commit/98074eea8605bfa1eefefa603765e2cf8bacfc40))
* improve test assertions with Assert.Multiple and cleanup ([e0e3ba7](https://github.com/st0o0/Signal.Bot/commit/e0e3ba710e20d3fd12fe8bdd335def3e07a62070))
* improve XML documentation across type models and requests ([1d2d4e6](https://github.com/st0o0/Signal.Bot/commit/1d2d4e6de6117a25a88d5557967ceb93b1d0bb90))
* migrate to shared workflows, renovate, and release-please ([75bcd79](https://github.com/st0o0/Signal.Bot/commit/75bcd7994d220185cecce832d52d6292889508cf))
* rename CI jobs for cleaner GitHub check names ([5fbe34f](https://github.com/st0o0/Signal.Bot/commit/5fbe34fb7e946197887449b98cf932dc043c12e0))
* rename TargetAuthorUuid to TargetAuthorId and use GroupInfoType enum ([75e77b7](https://github.com/st0o0/Signal.Bot/commit/75e77b709e65f9aa35190f9309ee6c49da7fdd6e))
* replace CodeQL with Trivy filesystem scan ([adb0ed6](https://github.com/st0o0/Signal.Bot/commit/adb0ed658982d295c40a94a17d6f5a50dfa2ac35))
* **security:** simplify permissions, add push trigger ([044fc03](https://github.com/st0o0/Signal.Bot/commit/044fc0333a283a27f11c0ffa5b738271d47bd5bd))
* **security:** use skip-dirs input instead of trivy.yaml ([e21b13e](https://github.com/st0o0/Signal.Bot/commit/e21b13e5d5ce48314a75d0d1c8da553e58ec9628))
* standardize test timeouts and replace DateTime.Now with TimeProvider ([6cc7a80](https://github.com/st0o0/Signal.Bot/commit/6cc7a802064066b10f44d98847f83be68ce70cee))
* Use collection expressions ([bc721e2](https://github.com/st0o0/Signal.Bot/commit/bc721e2e288db0da69fc6bcf079236e4e88f45dc))
