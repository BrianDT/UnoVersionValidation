# Issue 18597

https://github.com/unoplatform/uno/issues/18597


Also Issue #23232 ApplicationVersion set in the Revision part of the version number
https://github.com/unoplatform/uno/issues/23232

Current behavior:
The number set in
<ApplicationVersion>x</ApplicationVersion>
Should not be used as the revision number
On some operating systems this is used as a ever increasing build number across multiple versions

Expected behavior:
The ApplicationVersion should not be used as the Revision part of the version number

WASM and Android are correct, unable to validate iOS at present due to XCode version mismatch.
Upgraded to XCode 26.6 and Confirmed iOS is correct
