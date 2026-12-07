using Qualiswift.Native;
using System;

public class QualiswiftTests
{
    public static void test_001(Context c)
    {
        var loginPage = new LoginPage(c);

        // Step 1: Navigate to https://www.saucedemo.com/ (base path "/" assumed in context)
        c.navigate("/");

        // Step 2: Enter valid credentials for standard_user and password secret_sauce
        loginPage.Login("standard_user", "secret_sauce");

        // Verify redirection to Products page by asserting the page title text
        loginPage.AssertOnProductsPage();
    }

    // Private Page Object for SauceDemo Login Page
    private class LoginPage
    {
        private readonly Context c;

        // Element Ids as standardized
        private const string UserNameId = "user-name";
        private const string PasswordId = "password";
        private const string LoginButtonId = "login-button";
        private const string ProductsTitleClass = "title";

        public LoginPage(Context context)
        {
            this.c = context;
        }

        public void Login(string username, string password)
        {
            c.fill(UserNameId, username);
            c.fill(PasswordId, password);
            c.click(LoginButtonId);
        }

        public void AssertOnProductsPage()
        {
            // Wait for product title visible
            c.assertVisible(ProductsTitleClass);

            // Assert text on the products page title is 'Products'
            c.assertText(ProductsTitleClass, "Products");
        }
    }
}
