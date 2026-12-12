# Filing Coordinator

Prepares a guided handoff to an issuing office or professional for a reviewed business or IP packet. This independent Business Affairs agent is an administrative self-help tool. It cannot give individualized advice, represent anyone, sign, submit a filing or make a payment.

## Provider contract

Bind `business-affairs.filing-guide.v1` to the approved installation in the same business. The closed request and response schemas are in [csweet-plugin.json](csweet-plugin.json). Send a caller key, source code, selected procedure, and SHA-256 hashes of the displayed packet and the checked page. Both digests are opaque correlation values. They convey no permission. Never send identity, account details, document contents or signatures.

`FilingAgent.Guide` returns the same two hashes and three step codes. The first code selects the applicable preparation checklist. The last two require independent review and receipt tracking. The caller verifies both digests and checks that the route is appropriate before rendering its own copy.

| Selection | Handoff |
| --- | --- |
| CA, DE or WY corporate or LLC page | State registry |
| General SBA formation page, including sole and partnership checks | State and local offices |
| Patent with company or uncertain applicant | Registered practitioner |
| Patent with individual applicant | USPTO process and account review |
| Mark or copyright | Agency instructions and professional review |
| Permit or annual report | Original notice and issuer |

See [USPTO representation guidance](https://www.uspto.gov/web/offices/pac/mpep/s401.html). These choices organize records. The agent cannot decide who may act. A human handles any signature, fee and submission outside the app. The manager stores owner-reported outcomes separately from the receipt itself. No network, storage, model, account or transaction grants are requested.

## Verification

Run `dotnet test -c Release` and `./scripts/Test-Bundle.ps1` with .NET 10, Python 3 and PowerShell. The latter builds and verifies a framework-dependent Linux x64 package. Run the six-agent workflow in C-Sweet's `tests/CSweet.BusinessAffairsWorkflow.Tests` before release. Use reviewed releases and Installed Agents for deployment.
