Qualiswift approved plan: Login to OrangeHRM and Successfully Assign Leave to an Employee- 2
Version 2 · SHA-256 d11c3be43f87f20e220a6776e5e8c79bd0af10434670afcbe02235e9e1b8b9dd
1. Login to OrangeHRM with valid $VALID_USERNAME credentials
Case ID: TC-001
Story IDs: 461
Preconditions: OrangeHRM application is accessible; valid $VALID_USERNAME credentials exist.
1. Navigate to OrangeHRM login page at https://opensource-demo.orangehrmlive.com/web/index.php/auth/login
2. Enter Username as '$VALID_USERNAME'
3. Enter Password as '$VALID_PASSWORD'
4. Click the Login button
Step Expected: User should successfully log in to OrangeHRM and land on the Dashboard page.
Test Data: Username: $VALID_USERNAME, Password: $VALID_PASSWORD
Expected: User should successfully log in to OrangeHRM and land on the Dashboard page.
2. Dismiss Change Your Password popup after login
Case ID: TC-002
Story IDs: 461
Preconditions: User is logged in to OrangeHRM; 'Change your password' popup is displayed.
1. After logging in, observe if the 'Change your password' popup appears
2. Locate and click the OK button on the popup
Step Expected: The 'Change your password' popup should close successfully.
Expected: The 'Change your password' popup should close successfully.
3. Dismiss Google Chrome Save Password popup after login
Case ID: TC-003
Story IDs: 461
Preconditions: 'Change your password' popup has been dismissed; Google Chrome Save Password popup appears.
1. After dismissing the Change Password popup, check if the Google Chrome 'Save password?' popup appears
2. Verify the popup contains username '$VALID_USERNAME'
3. Click the 'No, thanks' button on the popup
Step Expected: The Google Chrome Save password popup should be dismissed, and the user should remain logged in to OrangeHRM.
Test Data: Username: $VALID_USERNAME
Expected: The Google Chrome Save password popup should be dismissed, and the user should remain logged in to OrangeHRM.
4. Verify presence of Quick Launch and Assign Leave option on Dashboard
Case ID: TC-004
Story IDs: 461
Preconditions: User is logged in and popups dismissed.
1. After successful login and popup dismissals, verify user is on the OrangeHRM Dashboard page
2. Locate the Quick Launch section on the Dashboard
3. Verify the Quick Launch section is displayed
4. Locate and identify the first option labeled 'Assign Leave'
Step Expected: Dashboard page and Quick Launch section should be displayed successfully with Assign Leave as the first option.
Expected: Dashboard page and Quick Launch section should be displayed successfully with Assign Leave as the first option.
5. Navigate to Assign Leave page via Quick Launch
Case ID: TC-005
Story IDs: 461
Preconditions: User is on Dashboard page with Quick Launch displayed.
1. Click the 'Assign Leave' option in the Quick Launch section
Step Expected: User should be navigated to the Assign Leave page and the Assign Leave form should be displayed.
Expected: User should be navigated to the Assign Leave page and the Assign Leave form should be displayed.
6. Select existing Employee Orange Test in Assign Leave form
Case ID: TC-006
Story IDs: 461
Preconditions: Assign Leave page is open; Employee 'Orange Test' exists in the system.
1. Locate the Employee Name field in Assign Leave form
2. Enter 'Orange Test' into the field
3. Select the matching employee from the autocomplete suggestions
Step Expected: Employee 'Orange Test' should be selected successfully in the Employee Name field.
Test Data: Employee Name: Orange Test
Expected: Employee 'Orange Test' should be selected successfully in the Employee Name field.
7. Select leave type CAN - Vacation with sufficient balance
Case ID: TC-007
Story IDs: 461
Preconditions: Assign Leave form is open; leave balance is sufficient for selected employee and leave type.
1. Locate the Leave Type dropdown in Assign Leave form
2. Select 'CAN - Vacation' leave type
3. Verify displayed leave balance is sufficient for one full day
Step Expected: The selected leave type 'CAN - Vacation' is displayed with sufficient leave balance for one full day.
Test Data: Leave Type: CAN - Vacation
Expected: The selected leave type 'CAN - Vacation' is displayed with sufficient leave balance for one full day.
8. Enter valid From Date and To Date for leave
Case ID: TC-008
Story IDs: 461
Preconditions: Assign Leave form is open with Employee and Leave Type selected.
1. Enter '2026-12-14' into From Date field
2. Enter '2026-12-14' into To Date field
3. Verify both dates are accepted and displayed correctly
Step Expected: The application accepts and displays the From Date and To Date as '2026-12-14'.
Test Data: From Date: 2026-12-14, To Date: 2026-12-14
Expected: The application accepts and displays the From Date and To Date as '2026-12-14'.
9. Select Duration as Full Day for leave
Case ID: TC-009
Story IDs: 461
Preconditions: Assign Leave form is open with dates selected.
1. Locate the Duration dropdown
2. Select 'Full Day' from the dropdown
Step Expected: Duration is set to 'Full Day' and displayed accordingly.
Test Data: Duration: Full Day
Expected: Duration is set to 'Full Day' and displayed accordingly.
10. Enter comments for leave assignment
Case ID: TC-010
Story IDs: 461
Preconditions: Assign Leave form is open with other fields filled.
1. Locate the Comments field in Assign Leave form
2. Enter 'Automation testing - Leave assignment' into the Comments field
Step Expected: Comments field displays 'Automation testing - Leave assignment' correctly.
Test Data: Comments: Automation testing - Leave assignment
Expected: Comments field displays 'Automation testing - Leave assignment' correctly.
11. Assign leave and verify confirmation popup
Case ID: TC-011
Story IDs: 461
Preconditions: Assign Leave form completely and correctly filled.
1. Verify all mandatory fields (Employee Name, Leave Type, From Date, To Date, Duration) are properly filled
2. Click the Assign button
3. Wait for application to process the leave assignment
4. Verify leave assignment confirmation popup is displayed
Step Expected: Leave should be assigned successfully and confirmation popup displayed.
Expected: Leave should be assigned successfully and confirmation popup displayed.
12. Dismiss leave assignment confirmation popup and verify leave assignment
Case ID: TC-012
Story IDs: 461
Preconditions: Leave assignment confirmation popup displayed after assigning leave.
1. Locate and click the OK button on the leave assignment confirmation popup
2. Verify the popup is dismissed
3. Verify the assigned leave is saved and reflected in employee's leave records
Step Expected: Confirmation popup closes; leave assignment is successfully saved and reflected in records.
Expected: Confirmation popup closes; leave assignment is successfully saved and reflected in records.
13. Handle absence of Change Your Password popup after login
Case ID: TC-013
Story IDs: 461
Preconditions: OrangeHRM application is accessible with valid $VALID_USERNAME login credentials.
1. Login to OrangeHRM using valid $VALID_USERNAME credentials.
2. Observe whether the 'Change your password' popup is displayed after login.
3. If the popup does not appear, continue working without dismissal steps.
4. Verify that the user remains logged in and dashboard loads successfully.
Step Expected: If the 'Change your password' popup is not displayed after login, the application proceeds normally and the user remains logged in with access to the dashboard without any errors.
Expected: If the 'Change your password' popup is not displayed after login, the application proceeds normally and the user remains logged in with access to the dashboard without any errors.
14. Handle absence of Google Chrome Save Password popup after login
Case ID: TC-014
Story IDs: 461
Preconditions: OrangeHRM application is accessible with valid $VALID_USERNAME login credentials.
1. Login to OrangeHRM using valid $VALID_USERNAME credentials and, if applicable, dismiss the 'Change your password' popup.
2. Observe whether the Google Chrome 'Save password?' popup is displayed after login.
3. If the popup does not appear, continue working without dismissal steps.
4. Verify that the user remains logged in and dashboard loads successfully.
Step Expected: If the Google Chrome 'Save password?' popup is not displayed, user stays logged in and can access the dashboard without interruption or errors.
Expected: If the Google Chrome 'Save password?' popup is not displayed, user stays logged in and can access the dashboard without interruption or errors.
15. Verify handling of leave type selection when leave balance is insufficient
Case ID: TC-015
Story IDs: 461
Preconditions: OrangeHRM application is accessible; $VALID_USERNAME logged in; Employee 'Orange Test' exists with known insufficient balance for selected leave type.
1. Login and navigate to the Assign Leave page.
2. In the Leave Type dropdown, select a leave type for which the employee Orange Test has insufficient leave balance.
3. Observe how the application responds to the selection.
4. Verify the displayed leave balance and any validation messages or restrictions preventing assignment.
5. Attempt to assign leave with insufficient balance if possible and observe behavior.
Step Expected: The application displays the correct leave balance for the selected leave type, and if the balance is insufficient, the user is prevented from assigning leave with appropriate feedback or validation messages.
Test Data: Employee: Orange Test, Leave Type: (choose leave type with insufficient balance)
Expected: The application displays the correct leave balance for the selected leave type, and if the balance is insufficient, the user is prevented from assigning leave with appropriate feedback or validation messages.
16. Test invalid login with incorrect username
Case ID: TC-016
Story IDs: 461
Preconditions: OrangeHRM application is accessible.
1. Navigate to the OrangeHRM login page.
2. Enter an invalid username such as 'Wrong$VALID_USERNAME'.
3. Enter the correct password '$VALID_PASSWORD'.
4. Click the Login button.
5. Verify the error message displayed and that the user cannot log in.
Step Expected: The application denies login and displays an appropriate error message indicating invalid username or credentials; user remains on the login page.
Test Data: Username: Wrong$VALID_USERNAME, Password: $VALID_PASSWORD
Expected: The application denies login and displays an appropriate error message indicating invalid username or credentials; user remains on the login page.
17. Test invalid login with incorrect password
Case ID: TC-017
Story IDs: 461
Preconditions: OrangeHRM application is accessible.
1. Navigate to the OrangeHRM login page.
2. Enter the valid username '$VALID_USERNAME'.
3. Enter an incorrect password such as 'wrongpassword'.
4. Click the Login button.
5. Verify the error message displayed and that the user cannot log in.
Step Expected: The application denies login and displays an appropriate error message indicating invalid password or credentials; user remains on the login page.
Test Data: Username: $VALID_USERNAME, Password: wrongpassword
Expected: The application denies login and displays an appropriate error message indicating invalid password or credentials; user remains on the login page.
18. Test selecting leave duration other than Full Day if supported
Case ID: TC-018
Story IDs: 461
Preconditions: OrangeHRM application is accessible; $VALID_USERNAME logged in; Employee exists with leave balance sufficient for selected duration.
1. Login and navigate to the Assign Leave page.
2. Locate the Duration dropdown in the Assign Leave form.
3. Select a duration option other than 'Full Day' if available, such as 'Half Day' or 'Multiple Days'.
4. Verify that the selected duration is reflected correctly in the form.
5. Attempt to assign leave using this duration and observe behavior and validation messages.
Step Expected: The application allows selection of duration options other than 'Full Day' if supported, reflects the selection correctly, and processes leave assignment accordingly without errors.
Test Data: Duration: Half Day (or other if available)
Expected: The application allows selection of duration options other than 'Full Day' if supported, reflects the selection correctly, and processes leave assignment accordingly without errors.
19. Verify leave assignment for date ranges spanning multiple days
Case ID: TC-019
Story IDs: 461
Preconditions: OrangeHRM application is accessible; $VALID_USERNAME logged in; Employee 'Orange Test' exists with sufficient balance for leave spanning multiple days.
1. Login and navigate to the Assign Leave page.
2. Enter '2026-12-14' as From Date.
3. Enter '2026-12-16' as To Date (three days total).
4. Select the appropriate leave type with sufficient balance for multiple days.
5. Fill other mandatory fields as usual.
6. Click Assign and verify confirmation popup.
7. Dismiss confirmation popup and verify leave assignment in employee records.
Step Expected: The application accepts leave date ranges spanning multiple days, processes the assignment successfully, and displays a confirmation popup. The leave assignment is reflected correctly in employee leave records covering the entire date range.
Test Data: From Date: 2026-12-14, To Date: 2026-12-16
Expected: The application accepts leave date ranges spanning multiple days, processes the assignment successfully, and displays a confirmation popup. The leave assignment is reflected correctly in employee leave records covering the entire date range.
20. Verify UI responsiveness and element availability on different screen sizes
Case ID: TC-020
Story IDs: 461
Preconditions: OrangeHRM application is accessible; $VALID_USERNAME logged in.
1. Login to OrangeHRM using $VALID_USERNAME credentials.
2. Resize the browser window to various screen sizes (e.g., desktop, tablet, mobile dimensions).
3. Verify presence and visibility of key UI elements: login fields, Dashboard, Quick Launch, Assign Leave page elements.
4. Verify that user can perform the leave assignment workflow at each screen size.
5. Note any layout or element display issues.
Step Expected: The application UI adapts responsively to different screen sizes, maintaining visibility and functionality of key elements without layout breakage or loss of functionality during the leave assignment workflow.
Expected: The application UI adapts responsively to different screen sizes, maintaining visibility and functionality of key elements without layout breakage or loss of functionality during the leave assignment workflow.
21. Test invalid login with empty username and valid password
Case ID: TC-021
Story IDs: 461
Preconditions: OrangeHRM application should be accessible.
1. Navigate to the OrangeHRM login page.
2. Leave the Username field empty.
3. Enter Password: $VALID_PASSWORD.
4. Click the Login button.
Step Expected: The login should fail and display an appropriate error message indicating the username is required.
Test Data: Username: ""; Password: "$VALID_PASSWORD"
Expected: The login should fail and display an appropriate error message indicating the username is required.
22. Test invalid login with valid username and empty password
Case ID: TC-022
Story IDs: 461
Preconditions: OrangeHRM application should be accessible.
1. Navigate to the OrangeHRM login page.
2. Enter Username: $VALID_USERNAME.
3. Leave the Password field empty.
4. Click the Login button.
Step Expected: The login should fail and display an appropriate error message indicating the password is required.
Test Data: Username: "$VALID_USERNAME"; Password: ""
Expected: The login should fail and display an appropriate error message indicating the password is required.
23. Verify behavior when required fields in Assign Leave form are left empty
Case ID: TC-023
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and navigated to Assign Leave page.
1. Login to OrangeHRM with valid $VALID_USERNAME credentials.
2. Navigate to the Assign Leave page via Quick Launch.
3. Leave Employee Name field empty.
4. Fill other fields with valid data.
5. Click the Assign button.
6. Repeat leaving Leave Type empty, then From Date, then To Date, then Duration empty in separate attempts.
Step Expected: The application should display validation error messages for each missing required field and prevent leave assignment.
Test Data: Employee Name: ""; Leave Type: valid; From Date: valid; To Date: valid; Duration: valid
Expected: The application should display validation error messages for each missing required field and prevent leave assignment.
24. Verify error handling when entering invalid date formats in From Date and To Date fields
Case ID: TC-024
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and on Assign Leave page.
1. Navigate to the Assign Leave page after login.
2. Enter Employee Name: Orange Test and select from autocomplete.
3. Enter Leave Type: CAN - Vacation with sufficient balance.
4. Enter invalid format in From Date field, e.g. '14-12-2026'.
5. Enter invalid format in To Date field, e.g. '12/14/2026'.
6. Click Assign.
7. Repeat for non-date strings like 'invalid'.
Step Expected: The application should reject invalid date formats, show a validation error, and prevent leave assignment until corrected.
Test Data: From Date: '14-12-2026', 'invalid'; To Date: '12/14/2026', 'invalid'
Expected: The application should reject invalid date formats, show a validation error, and prevent leave assignment until corrected.
25. Verify UI messages when assigning leave on non-working days (weekends or company holidays)
Case ID: TC-025
Story IDs: 461
Preconditions: $VALID_USERNAME logged in; Employee and leave type exist; knowledge of non-working days required.
1. Login and navigate to Assign Leave page.
2. Select Employee Orange Test.
3. Select Leave Type CAN - Vacation with sufficient balance.
4. Enter From Date and To Date as a weekend date or known holiday.
5. Select Duration as Full Day.
6. Click Assign.
Step Expected: The application should display a warning or error message about non-working days selection and should prevent assignment on those dates if policy restricts.
Test Data: From Date and To Date as weekend or holiday date (date values dependent on test calendar)
Expected: The application should display a warning or error message about non-working days selection and should prevent assignment on those dates if policy restricts.
26. Verify leave assignment cancellation flow after partial form entry
Case ID: TC-026
Story IDs: 461
Preconditions: $VALID_USERNAME logged in and at Assign Leave page.
1. Login to OrangeHRM and navigate to Assign Leave page.
2. Fill in some fields, e.g., Employee Name: Orange Test, Leave Type: CAN - Vacation.
3. Do not complete dates or duration.
4. Click Cancel button or navigate away from the Assign Leave page if available.
5. Confirm cancellation if prompted.
Step Expected: The form should reset or navigate away without saving data, no leave assignment should be made, and the user returns to previous or dashboard page.
Test Data: Partial leave assignment form data
Expected: The form should reset or navigate away without saving data, no leave assignment should be made, and the user returns to previous or dashboard page.
27. Verify system behavior when network is interrupted during leave assignment
Case ID: TC-027
Story IDs: 461
Preconditions: $VALID_USERNAME logged in and at Assign Leave page; capability to simulate network interruption.
1. Login and navigate to Assign Leave page.
2. Complete all fields with valid data for leave assignment.
3. Disconnect network or simulate network failure.
4. Click the Assign button.
5. Observe system behavior.
Step Expected: The application should handle the interruption gracefully, display an error or retry option, and not assign leave until network is restored.
Test Data: Valid leave assignment data during simulated network failure
Expected: The application should handle the interruption gracefully, display an error or retry option, and not assign leave until network is restored.
28. Verify audit trail or logs for leave assignment transactions
Case ID: TC-028
Story IDs: 461
Preconditions: $VALID_USERNAME completed a leave assignment; auditing or logging system enabled and accessible.
1. Perform a successful leave assignment following the standard workflow.
2. Access the system audit logs or leave assignment history for Employee Orange Test.
3. Verify that the leave assignment details including assigned date, leave type, duration, admin user, and timestamp are correctly recorded.
Step Expected: The leave assignment transaction should be accurately logged in audit trail or leave history with all relevant details.
Test Data: Data from successful leave assignment test
Expected: The leave assignment transaction should be accurately logged in audit trail or leave history with all relevant details.
29. Test invalid login with both username and password empty
Case ID: TC-029
Story IDs: 461
Preconditions: OrangeHRM application accessible.
1. Navigate to the OrangeHRM login page at https://opensource-demo.orangehrmlive.com/web/index.php/auth/login.
2. Leave the Username field empty.
3. Leave the Password field empty.
4. Click the Login button.
Step Expected: The system should display an appropriate error message indicating that username and password are required. Login should be denied, and user should remain on the login page.
Test Data: Username: ""; Password: ""
Expected: The system should display an appropriate error message indicating that username and password are required. Login should be denied, and user should remain on the login page.
30. Verify system behavior when exceeding leave balance during assignment
Case ID: TC-030
Story IDs: 461
Preconditions: Employee Orange Test exists with insufficient leave balance for requested leave.
1. Log in to OrangeHRM using valid $VALID_USERNAME credentials.
2. Dismiss any post-login popups if displayed.
3. Navigate to the Dashboard and locate Quick Launch section.
4. Click on Assign Leave.
5. In the Assign Leave form, enter Employee Name: Orange Test and select the matching employee from autocomplete.
6. Select Leave Type as 'CAN - Vacation' which currently has insufficient balance for the requested leave duration.
7. Enter From Date and To Date such that requested leave days exceed the employee's leave balance.
8. Complete other mandatory fields as required.
9. Click the Assign button.
Step Expected: The system should prevent assigning leave exceeding available balance and display a clear, informative error message. Leave should not be assigned.
Test Data: Employee: Orange Test; Leave Type: CAN - Vacation; Leave dates exceeding balance
Expected: The system should prevent assigning leave exceeding available balance and display a clear, informative error message. Leave should not be assigned.
31. Verify leave assignment with half-day duration if supported
Case ID: TC-031
Story IDs: 461
Preconditions: Leave duration options include Half Day, Employee has sufficient leave balance.
1. Log in as $VALID_USERNAME and dismiss any popups.
2. Navigate to Assign Leave page via Quick Launch.
3. Enter Employee Name: Orange Test and select from suggestions.
4. Select Leave Type: CAN - Vacation with sufficient balance.
5. Enter valid From Date and To Date (same day).
6. Locate Duration dropdown and select 'Half Day' (if available).
7. Enter comments as 'Automation testing - Half Day leave'.
8. Click Assign.
9. Observe system behavior.
Step Expected: Leave assignment with 'Half Day' duration should be accepted if supported, and confirmation popup should appear.
Test Data: Duration: Half Day
Expected: Leave assignment with 'Half Day' duration should be accepted if supported, and confirmation popup should appear.
32. Verify field length limits and input validation for comments
Case ID: TC-032
Story IDs: 461
Preconditions: Employee exists and has sufficient leave balance.
1. Log in as $VALID_USERNAME, dismiss popups, navigate to Assign Leave page.
2. Select Employee: Orange Test, Leave Type: CAN - Vacation with sufficient balance.
3. Enter leave dates for a valid working day.
4. Select Duration as Full Day.
5. Enter a comment exceeding typical length limits (e.g., 500+ characters).
6. Click Assign.
Step Expected: Application should either accept the long comment or display a validation message restricting comment length. No system errors should occur. Leave assignment proceeds only if input is valid.
Test Data: Comments: String of 500+ characters
Expected: Application should either accept the long comment or display a validation message restricting comment length. No system errors should occur. Leave assignment proceeds only if input is valid.
33. Verify session timeout behavior during leave assignment process
Case ID: TC-033
Story IDs: 461
Preconditions: Session timeout is configured for the application, $VALID_USERNAME is logged in.
1. Log in as $VALID_USERNAME and dismiss popups.
2. Navigate to Assign Leave page via Quick Launch.
3. Fill in Employee Name, Leave Type, From and To Dates, Duration fields.
4. Remain idle on the page past the expected session timeout duration.
5. Attempt to click Assign button after session timeout period.
6. Observe system behavior.
Step Expected: Application should prompt the user to log in again or show session timeout message. Leave assignment should not be processed without re-authentication.
Test Data: Any valid leave assignment data
Expected: Application should prompt the user to log in again or show session timeout message. Leave assignment should not be processed without re-authentication.
34. Verify UI and error messages when assigning leave to inactive employee
Case ID: TC-034
Story IDs: 461
Preconditions: An employee exists in the system marked as inactive or does not exist.
1. Log in as $VALID_USERNAME and dismiss popups.
2. Navigate to Assign Leave page.
3. Enter an inactive employee's name or a non-existent employee name in the Employee Name field.
4. Select Leave Type, dates, duration, comments as normal.
5. Attempt to assign leave by clicking Assign.
Step Expected: Application should display an error message indicating the employee is inactive or not found, preventing leave assignment.
Test Data: Employee Name: Inactive Employee
Expected: Application should display an error message indicating the employee is inactive or not found, preventing leave assignment.
35. Verify system behavior when user tries to assign overlapping leave dates for the same employee
Case ID: TC-035
Story IDs: 461
Preconditions: Employee Orange Test has pre-existing approved leave covering overlapping dates.
1. Log in as $VALID_USERNAME, dismiss popups.
2. Navigate to Assign Leave page.
3. Select Employee Orange Test.
4. Assign leave for a date range that overlaps with an existing approved leave for the same employee.
5. Complete all required fields accordingly.
6. Click Assign button.
Step Expected: The system should detect overlapping leave dates and display a warning or error message preventing duplicate leave assignment.
Test Data: Date range overlapping with existing approved leave
Expected: The system should detect overlapping leave dates and display a warning or error message preventing duplicate leave assignment.
36. Verify system reaction to invalid date ranges where To Date is before From Date
Case ID: TC-036
Story IDs: 461
Preconditions: $VALID_USERNAME user is logged in and on Assign Leave page; Employee Orange Test exists; sufficient leave balance for CAN - Vacation; working day date selected.
1. Log in as $VALID_USERNAME user to OrangeHRM.
2. Navigate to Assign Leave page via Quick Launch.
3. Enter Employee Name: Orange Test and select from suggestions.
4. Select Leave Type: CAN - Vacation (ensure sufficient balance).
5. Enter From Date as 2026-12-15.
6. Enter To Date as 2026-12-14 (To Date before From Date).
7. Fill in Duration as Full Day.
8. Enter comments as Automation testing - Leave assignment.
9. Click Assign button.
Step Expected: The system should display an appropriate error message indicating that the To Date cannot be before the From Date and prevent leave assignment.
Test Data: Employee Name: Orange Test; Leave Type: CAN - Vacation; From Date: 2026-12-15; To Date: 2026-12-14; Duration: Full Day; Comments: Automation testing - Leave assignment
Expected: The system should display an appropriate error message indicating that the To Date cannot be before the From Date and prevent leave assignment.
37. Verify accessibility and keyboard navigation on Assign Leave page
Case ID: TC-037
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and on Assign Leave page.
1. Log in as $VALID_USERNAME user to OrangeHRM.
2. Navigate to Assign Leave page via Quick Launch using keyboard only.
3. Using keyboard: TAB through all form fields on Assign Leave page (Employee Name, Leave Type, From Date, To Date, Duration, Comments, Assign button).
4. Use keyboard to select autocomplete suggestions for Employee Name.
5. Use keyboard to select Leave Type dropdown and choose CAN - Vacation.
6. Use keyboard to enter dates and select Duration.
7. Navigate to Assign button using keyboard and trigger click using keyboard (Enter or Space).
Step Expected: All form fields, popups, and buttons on Assign Leave page should be accessible and operable using keyboard only, following logical tab order, no keyboard traps, and popup dialogs should be focus trapped and dismissible via keyboard.
Test Data: Valid $VALID_USERNAME login credentials and valid leave assignment data as per test environment.
Expected: All form fields, popups, and buttons on Assign Leave page should be accessible and operable using keyboard only, following logical tab order, no keyboard traps, and popup dialogs should be focus trapped and dismissible via keyboard.
38. Verify admin logout flow after leave assignment
Case ID: TC-038
Story IDs: 461
Preconditions: $VALID_USERNAME user has logged in and performed a successful leave assignment.
1. Log in as $VALID_USERNAME user to OrangeHRM.
2. Assign leave successfully to Employee Orange Test as per valid data.
3. After leave assignment confirmation popup is dismissed, locate and click the Logout button or link.
4. Verify that the user is redirected to the OrangeHRM login page.
Step Expected: $VALID_USERNAME user should be able to log out successfully after leave assignment, and the system should return to the login page without errors or residual session.
Test Data: $VALID_USERNAME credentials and successful leave assignment completion.
Expected: $VALID_USERNAME user should be able to log out successfully after leave assignment, and the system should return to the login page without errors or residual session.
39. Validate leave assignment audit trail or logs for compliance
Case ID: TC-039
Story IDs: 461
Preconditions: $VALID_USERNAME user is logged in and has permissions to view audit logs; audit trail functionality is enabled.
1. Complete a successful leave assignment for Employee Orange Test using valid leave data.
2. Access the audit trail or logs section available to $VALID_USERNAME user or via backend (if access provided).
3. Locate the record for the recent leave assignment.
4. Verify that the audit trail/log contains correct details: $VALID_USERNAME username, employee name, leave type, dates, duration, comments, timestamp, and assignment action.
Step Expected: The leave assignment should be properly logged in the audit trail with all relevant details for compliance and tracking.
Test Data: Leave assignment performed with valid test data.
Expected: The leave assignment should be properly logged in the audit trail with all relevant details for compliance and tracking.
40. Verify UI handling when Assign Leave page form fields are disabled or read-only due to user permissions
Case ID: TC-040
Story IDs: 461
Preconditions: User logged in has restricted access affecting Assign Leave form fields.
1. Log in as $VALID_USERNAME user or a user with restricted permissions, if supported.
2. Navigate to Assign Leave page via Quick Launch.
3. Verify whether any form fields (Employee Name, Leave Type, Date fields, Duration, Comments) are disabled or read-only based on permission levels.
4. Attempt to enter or modify data in disabled/readonly fields.
5. Verify system response or message displayed when attempting to interact with disabled fields.
Step Expected: Form fields should be correctly disabled or read-only when user lacks permissions, with clear indication to user why fields cannot be edited; system should prevent data entry in such fields.
Test Data: $VALID_USERNAME or restricted user credentials depending on permissions.
Expected: Form fields should be correctly disabled or read-only when user lacks permissions, with clear indication to user why fields cannot be edited; system should prevent data entry in such fields.
41. Test multiple leave assignments in a single session and system stability
Case ID: TC-041
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and valid leave balances available.
1. Log in as $VALID_USERNAME user to OrangeHRM.
2. Navigate to Assign Leave page.
3. Perform leave assignment for Employee Orange Test with valid data.
4. Dismiss confirmation popup.
5. Repeat leave assignment process with different dates or comments for the same employee multiple times (e.g., 3 times).
6. Observe system behavior for any slowdowns, errors or crashes.
Step Expected: System should allow multiple leave assignments consecutively within a single session without errors, slowdowns or data inconsistencies.
Test Data: Multiple leave assignments with varied dates and comments.
Expected: System should allow multiple leave assignments consecutively within a single session without errors, slowdowns or data inconsistencies.
42. Verify behavior on network failures specifically during leave submission
Case ID: TC-042
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and on Assign Leave page; network failure can be simulated.
1. Log in as $VALID_USERNAME user to OrangeHRM.
2. Navigate to Assign Leave page.
3. Fill form with valid leave assignment data.
4. Simulate network failure or disconnect internet before clicking Assign button.
5. Attempt to assign leave.
6. Observe any error messages or system responses.
7. Restore network connection.
8. Retry assigning leave or recover session.
9. Verify leave assignment status.
Step Expected: The system should handle network interruptions gracefully by showing appropriate error messages, allowing retry, and preventing partial or duplicate leave assignments.
Test Data: Valid leave data; network failure simulation.
Expected: The system should handle network interruptions gracefully by showing appropriate error messages, allowing retry, and preventing partial or duplicate leave assignments.
43. Check system notifications or email alerts generated after leave assignment
Case ID: TC-043
Story IDs: 461
Preconditions: Email server and notifications configured properly; access to email inbox for test employee.
1. Complete a successful leave assignment for Employee Orange Test as $VALID_USERNAME user.
2. Verify if any system notifications are displayed within the application confirming assignment.
3. Check the email inbox of Employee Orange Test or related configured test email if possible for leave assignment notification email.
4. Verify the content of notification/email matches the assigned leave details.
Step Expected: System notifications or emails should be sent and contain accurate leave assignment details to relevant stakeholders.
Test Data: Successful leave assignment; access to notification or email system.
Expected: System notifications or emails should be sent and contain accurate leave assignment details to relevant stakeholders.
44. Verify behavior when Assign Leave page form fields are disabled or read-only due to user permissions
Case ID: TC-044
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in to OrangeHRM with assigned permissions restricting editing of Assign Leave fields.
1. Login as $VALID_USERNAME user to OrangeHRM application using valid credentials.
2. Navigate to the Assign Leave page via Quick Launch on the Dashboard.
3. Verify whether form fields (Employee Name, Leave Type, From Date, To Date, Duration, Comments) are disabled or read-only due to user permissions.
4. Attempt to enter or modify data in disabled or read-only fields.
5. Verify system behavior and messages displayed when user tries to interact with disabled or read-only fields.
Step Expected: If form fields are disabled or read-only, user should not be able to modify them and appropriate message or indication should be displayed. The system should prevent editing as per user permissions without errors.
Expected: If form fields are disabled or read-only, user should not be able to modify them and appropriate message or indication should be displayed. The system should prevent editing as per user permissions without errors.
45. Test multiple leave assignments in a single session and system stability
Case ID: TC-045
Story IDs: 461
Preconditions: OrangeHRM accessible; $VALID_USERNAME user logged in; multiple employees or leave dates available; sufficient leave balances available for assignments.
1. Login as $VALID_USERNAME user with valid credentials.
2. Navigate to the Assign Leave page.
3. For each of three different valid employees or the same employee with different leave dates:
4. - Enter Employee Name and select from suggestions.
5. - Select valid Leave Type with sufficient balance.
6. - Enter valid From and To Dates.
7. - Select Duration as Full Day.
8. - Enter valid comments.
9. - Click Assign button and confirm leave assignment.
10. Verify the confirmation popup appears and dismiss it each time.
11. Repeat steps for all three leave assignments within the same logged-in session.
12. Observe system performance and responsiveness throughout the process.
Step Expected: All leave assignments should be successfully processed in a single session with confirmation for each. The system should remain stable and responsive without errors or slowdowns.
Expected: All leave assignments should be successfully processed in a single session with confirmation for each. The system should remain stable and responsive without errors or slowdowns.
46. Verify behavior on network failures during leave form input
Case ID: TC-046
Story IDs: 461
Preconditions: Network conditions can be controlled to simulate failures; $VALID_USERNAME user logged in; Assign Leave page accessible.
1. Login as $VALID_USERNAME user and navigate to Assign Leave page.
2. Start to fill out the Assign Leave form with valid data.
3. Simulate network interruption or drop connection before completing the form.
4. Try to continue entering data or submitting the form during network failure.
5. Observe system behavior and error messages displayed during data entry and on submission attempts.
6. Restore network connectivity and verify form data persistence or clearance.
Step Expected: Application should handle network failures gracefully during form input by displaying meaningful error messages or warnings. Data entered before failure should be handled appropriately (saved, warning, or cleared) without application crash.
Expected: Application should handle network failures gracefully during form input by displaying meaningful error messages or warnings. Data entered before failure should be handled appropriately (saved, warning, or cleared) without application crash.
47. Check system-generated notifications or email alerts on leave assignment completion
Case ID: TC-047
Story IDs: 461
Preconditions: Leave assignment successfully completed; system configured to send notifications or emails; access to notification channels or email inbox for verification.
1. Login as $VALID_USERNAME user and assign leave to an employee with valid data.
2. After successful leave assignment, verify if the system generates any notification within the application (eg. notification bell, alert section).
3. Verify if any email notification is sent to the employee or $VALID_USERNAME user confirming the leave assignment (requires access to test email or notification system).
4. Check notification content for accuracy regarding leave details.
Step Expected: System should generate appropriate notifications or email alerts confirming leave assignment completion containing correct leave details. Notifications should be accessible and understandable to intended recipients.
Expected: System should generate appropriate notifications or email alerts confirming leave assignment completion containing correct leave details. Notifications should be accessible and understandable to intended recipients.
48. Verify UI responsiveness and error handling when Save Password popup appears mid-session
Case ID: TC-048
Story IDs: 461
Preconditions: Chrome Save Password popup enabled and capable of appearing mid-session; $VALID_USERNAME user logged in.
1. Login as $VALID_USERNAME user and dismiss Change your password popup if displayed.
2. Allow Chrome Save Password popup to appear mid-session (e.g., refresh or re-login).
3. When Save Password popup appears, verify UI functionality behind the popup.
4. Attempt normal application interactions like navigation to Dashboard or Assign Leave page without dismissing popup.
5. Then dismiss Save Password popup using No, thanks option.
6. Confirm application remains stable and user session persists post-dismissal.
Step Expected: The Save Password popup should not block essential UI controls in a disruptive way. Application should handle popup gracefully, allow dismissal, and maintain user session and functionality without errors.
Expected: The Save Password popup should not block essential UI controls in a disruptive way. Application should handle popup gracefully, allow dismissal, and maintain user session and functionality without errors.
49. Validate system response when assigning leave for inactive employees or terminated staff
Case ID: TC-049
Story IDs: 461
Preconditions: Inactive or terminated employee records exist in the application.
1. Login as $VALID_USERNAME user and navigate to Assign Leave page.
2. Enter an inactive or terminated employee's name in Employee Name field.
3. Observe autocomplete suggestions and attempt to select this employee.
4. Try to proceed with leave assignment by entering valid leave details and submitting.
5. Verify messages or errors displayed by the system in response.
6. Confirm leave assignment is prevented or rejected appropriately.
Step Expected: System should prevent assigning leave to inactive or terminated employees by disabling selection or showing appropriate error messages and not allowing submission.
Expected: System should prevent assigning leave to inactive or terminated employees by disabling selection or showing appropriate error messages and not allowing submission.
50. Test session timeout handling during leave assignment process
Case ID: TC-050
Story IDs: 461
Preconditions: Session timeout configured and set to expire; $VALID_USERNAME user logged in and active on Assign Leave page.
1. Login as $VALID_USERNAME user and navigate to Assign Leave page.
2. Begin filling out leave assignment form with valid data.
3. Simulate session timeout by remaining inactive beyond session expiry time or forcibly expiring session.
4. Attempt to submit the leave assignment after session timeout.
5. Observe system behavior, messages, and whether data is retained or lost.
6. Verify user is appropriately prompted to log in again or session is renewed.
Step Expected: Upon session timeout, the system should prevent further processing without re-authentication, inform the user of session expiration, and ideally preserve entered data or prompt for re-entry after login.
Expected: Upon session timeout, the system should prevent further processing without re-authentication, inform the user of session expiration, and ideally preserve entered data or prompt for re-entry after login.
51. Verify behavior on network failures during leave submission
Case ID: TC-051
Story IDs: 461
Preconditions: OrangeHRM application accessible; $VALID_USERNAME user available; Employee Orange Test exists; Sufficient leave balance; Valid working day selected.
1. Perform a valid login using $VALID_USERNAME credentials.
2. Navigate to the Assign Leave page via Quick Launch.
3. Fill in all required fields for leave assignment with valid data.
4. Simulate a network failure or loss of connectivity specifically on clicking the Assign button to submit leave.
5. Observe system behavior and any error messages or retries.
6. Restore network connectivity and attempt to submit leave again.
Step Expected: The system should show an appropriate error message for network failure and allow retry without data loss after connectivity is restored.
Test Data: $VALID_USERNAME/login credentials; Employee: Orange Test; Leave Type: CAN - Vacation; Dates: 2026-12-14
Expected: The system should show an appropriate error message for network failure and allow retry without data loss after connectivity is restored.
52. Verify audit trail or logs creation and accuracy for leave assignment transactions
Case ID: TC-052
Story IDs: 461
Preconditions: OrangeHRM application accessible; $VALID_USERNAME user and employee exist; Leave assigned successfully.
1. Login as $VALID_USERNAME and successfully assign leave to employee Orange Test per valid test data.
2. Access the audit trail or system logs interface where leave assignment transactions are recorded.
3. Locate the record corresponding to the leave just assigned.
4. Verify that the log contains correct details: $VALID_USERNAME user name, employee name, leave type, dates, duration, comments, and timestamp.
5. Validate that the log entry matches input data and confirms successful assignment.
Step Expected: Audit trail/logs should capture accurate and complete details of the leave assignment transaction.
Test Data: $VALID_USERNAME/login credentials; Employee Orange Test; Leave Type CAN - Vacation; Dates 2026-12-14
Expected: Audit trail/logs should capture accurate and complete details of the leave assignment transaction.
53. Verify system behavior when assigning overlapping leave dates for the same employee
Case ID: TC-053
Story IDs: 461
Preconditions: OrangeHRM application accessible; Employee has previously assigned leave on 2026-12-14; $VALID_USERNAME user logged in; Sufficient leave balance.
1. Log in as $VALID_USERNAME and navigate to Assign Leave page.
2. Select employee Orange Test.
3. Select leave type CAN - Vacation with sufficient balance.
4. Enter leave dates that overlap with previously assigned leave for the employee (e.g., an already assigned date 2026-12-14).
5. Attempt to assign leave for overlapping dates.
6. Observe system behavior and message.
Step Expected: The system should detect overlapping leave dates and prevent assignment, displaying an appropriate error or warning message.
Test Data: Employee: Orange Test; Leave Type: CAN - Vacation; Overlapping dates: 2026-12-14
Expected: The system should detect overlapping leave dates and prevent assignment, displaying an appropriate error or warning message.
54. Verify leave assignment cancellation functionality after form partial completion
Case ID: TC-054
Story IDs: 461
Preconditions: OrangeHRM accessible; $VALID_USERNAME logged in; Assign Leave page loaded.
1. Log in as $VALID_USERNAME and navigate to Assign Leave page.
2. Begin filling the Assign Leave form fields partially (e.g., enter Employee Name and Leave Type).
3. Click a Cancel or Reset button if present on the form.
4. Confirm or navigate away if confirmation prompt appears.
5. Verify that data entered is cleared or form is reset as expected.
6. Return to Assign Leave page and confirm form is blank.
Step Expected: The leave assignment form should allow cancellation or reset after partial completion and clear entered data without assigning leave.
Test Data: Partial form data: Employee Orange Test, Leave Type CAN - Vacation
Expected: The leave assignment form should allow cancellation or reset after partial completion and clear entered data without assigning leave.
55. Verify UI accessibility features on Assign Leave page
Case ID: TC-055
Story IDs: 461
Preconditions: OrangeHRM accessible; $VALID_USERNAME logged in; Assign Leave page available.
1. Log in as $VALID_USERNAME and navigate to Assign Leave page using keyboard only (Tab, Shift+Tab).
2. Verify the tab order moves logically through all form controls.
3. Check presence of accessible labels for all input fields and buttons.
4. Use screen reader or accessibility inspector tools to verify ARIA roles and descriptions.
5. Attempt to fill and submit leave assignment using keyboard only.
6. Observe for any accessibility warnings or failures.
Step Expected: Assign Leave page should be fully navigable via keyboard, have correct accessible labels and roles, and support screen reader usage for all elements.
Expected: Assign Leave page should be fully navigable via keyboard, have correct accessible labels and roles, and support screen reader usage for all elements.
56. Verify admin logout flow immediately after leave assignment completion
Case ID: TC-056
Story IDs: 461
Preconditions: OrangeHRM accessible; $VALID_USERNAME user exists; Leave assigned successfully.
1. Log in as $VALID_USERNAME and successfully complete a leave assignment.
2. Upon confirmation popup dismissal, locate and click the logout option or button.
3. Verify user is logged out and redirected to the Login page.
4. Attempt to navigate back to Dashboard or Assign Leave pages and ensure access is denied without login.
Step Expected: $VALID_USERNAME should be logged out successfully, redirected to login page, and protected pages should not be accessible without authentication.
Test Data: $VALID_USERNAME login credentials; Leave assignment test data per requirements.
Expected: $VALID_USERNAME should be logged out successfully, redirected to login page, and protected pages should not be accessible without authentication.
57. Verify system notifications or email alerts generated after leave assignment
Case ID: TC-057
Story IDs: 461
Preconditions: Leave is successfully assigned to the employee as per previous scenarios. Email configuration and notification settings are active.
1. Assign leave to an employee using valid test data as per ACs.
2. Monitor the system for any notifications or email alerts triggered by the leave assignment.
3. Check admin user's email inbox for a leave assignment notification email (if email configured).
4. Verify the content of the notification/email corresponds to the assigned leave details (employee, dates, leave type).
Step Expected: The system should generate appropriate notifications or email alerts confirming the leave assignment. The notification/email content should accurately reflect the leave details assigned.
Test Data: Leave assignment details as per provided test data (Employee: Orange Test, Leave Type: CAN - Vacation, From Date: 2026-12-14, To Date: 2026-12-14)
Expected: The system should generate appropriate notifications or email alerts confirming the leave assignment. The notification/email content should accurately reflect the leave details assigned.
58. Verify behavior on network failures during leave form input phase
Case ID: TC-058
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and on Assign Leave page.
1. Login to the OrangeHRM application as $VALID_USERNAME and navigate to the Assign Leave page.
2. While entering the leave details (Employee name, Leave Type, Dates, Duration), simulate a network failure (e.g., disconnect network or use dev tools to throttle offline).
3. Attempt to continue entering data and observe system behavior.
4. Restore network connection and verify if unsaved input is retained or the form is reset.
5. Attempt to submit the leave assignment after network restoration.
Step Expected: The application should handle network failures gracefully without data loss if possible or present clear messages about offline status. Upon network restoration, the form should allow continuation. Leave assignment submission should succeed post reconnection.
Test Data: Partial leave assignment input before network failure simulation.
Expected: The application should handle network failures gracefully without data loss if possible or present clear messages about offline status. Upon network restoration, the form should allow continuation. Leave assignment submission should succeed post reconnection.
59. Verify behavior when assigning leave to inactive or terminated employees
Case ID: TC-059
Story IDs: 461
Preconditions: At least one inactive or terminated employee record exists in the system.
1. Login as $VALID_USERNAME and navigate to the Assign Leave page.
2. Attempt to assign leave to an employee who is marked as inactive or terminated in the system.
3. Enter all required leave details with valid test data.
4. Attempt to submit the leave assignment form.
5. Observe the system response and messages displayed.
Step Expected: The system should prevent assigning leave to inactive or terminated employees and display an appropriate error or info message indicating the employee's status prevents leave assignment.
Test Data: Use employee data corresponding to inactive or terminated staff (e.g., Employee Name: "Inactive Employee")
Expected: The system should prevent assigning leave to inactive or terminated employees and display an appropriate error or info message indicating the employee's status prevents leave assignment.
60. Test session timeout handling during leave assignment process
Case ID: TC-060
Story IDs: 461
Preconditions: $VALID_USERNAME user logged in and session timeout is configured in the system.
1. Login as $VALID_USERNAME and navigate to Assign Leave page.
2. Begin filling out the leave assignment form with valid data.
3. Do not perform any interaction for a time longer than the system's session timeout period (unknown duration).
4. After timeout period, try to interact with the page or submit the form.
5. Verify system behavior on session expiration and any messaging presented.
Step Expected: Upon session timeout, the system should prompt the user to login again or automatically redirect to the login page. Any unsaved leave assignment data may be lost, and appropriate user feedback should be given.
Test Data: Partial leave assignment data during idle period.
Expected: Upon session timeout, the system should prompt the user to login again or automatically redirect to the login page. Any unsaved leave assignment data may be lost, and appropriate user feedback should be given.
61. Verify UI and error messages when Save Password popup appears mid-session
Case ID: TC-061
Story IDs: 461
Preconditions: $VALID_USERNAME logged in and working on Assign Leave page; ability to simulate Save Password popup mid-session.
1. Login as $VALID_USERNAME and dismiss initial Google Chrome Save Password popup if shown.
2. During the middle of the leave assignment form filling, trigger or simulate the Save Password popup appearance (e.g., by changing the password or using browser dev tools).
3. Verify that the Save Password popup displays the correct username $VALID_USERNAME.
4. Click No, thanks on the popup.
5. Verify that the popup is dismissed and the user remains on the Assign Leave page with all entered data intact.
6. Continue and complete the leave assignment process.
Step Expected: The Save Password popup should display correct user info. Clicking No, thanks should dismiss the popup without disrupting the Assign Leave workflow or losing entered data. The user should continue the leave assignment successfully.
Test Data: Valid $VALID_USERNAME username and partial valid leave assignment data.
Expected: The Save Password popup should display correct user info. Clicking No, thanks should dismiss the popup without disrupting the Assign Leave workflow or losing entered data. The user should continue the leave assignment successfully.
