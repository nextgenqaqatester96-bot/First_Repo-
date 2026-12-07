# SauceDemo Login Test

## Overview
This test suite contains a Playwright C# test for verifying the login functionality of the SauceDemo web application.

## Test Case
- **1. Login Functionality Test for SauceDemo Application**
  - Navigate to https://www.saucedemo.com/
  - Perform a login with the valid standard_user credentials.
  - Verify successful login by asserting the user is redirected to the Products page.

## Setup and Run Instructions

1. **Pre-requisites:**
   - .NET SDK installed (compatible with your environment)
   - Chrome browser installed
   - Qualiswift.Native runtime and environment configured

2. **Run the test:**
   - Place `QualiswiftTests.cs` in your test project directory.
   - Configure base URL of the test environment to `https://www.saucedemo.com/`.
   - Execute the test using your test runner with Qualiswift support.

## Notes
- Test credentials are supplied through variables in the test source, matching approved requirements.
- No credential values are hardcoded beyond the approved username and password from requirements.
- Password masking and error messages for invalid login are not tested due to lack of exact UI element information.

## Limitations
- This test covers only successful login flow.
- Error message validations and other user types are not implemented due to missing evidence.

## Files
- `QualiswiftTests.cs` - contains the login test case implementation.
- `qualiswift.native.json` - Qualiswift runtime manifest (provided by tool, null here).