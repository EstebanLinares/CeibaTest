@UI
Feature: Authentication
  As a Swag Labs user
  I want only valid credentials to grant access
  So that the store is protected

  Users are referred to by business alias; their credentials come from configuration.

  @TC-UI-01 @blocker
  Scenario: Valid credentials open the product catalog
    Given I am logged in as the standard user
    Then I see the product catalog

  @normal
  Scenario Outline: Invalid credentials are rejected
    Given I am on the login page
    When I log in as the "<user>"
    Then I see the login error "<error>"
    And I stay on the login page

    @TC-UI-02
    Examples: Locked out user
      | user            | error                                               |
      | locked out user | Epic sadface: Sorry, this user has been locked out. |

    @TC-UI-03
    Examples: Wrong password
      | user                                | error                                                                     |
      | standard user with a wrong password | Epic sadface: Username and password do not match any user in this service |

    @TC-UI-04
    Examples: Empty username
      | user                  | error                              |
      | user without username | Epic sadface: Username is required |
