@UI
Feature: Cart and checkout validations
  As a Swag Labs customer
  I want the cart and the checkout form to validate my actions
  So that I only place orders with the products and data I intend

  Background:
    Given I am logged in as the standard user

  @TC-UI-07 @Smoke @critical
  Scenario: Remove the most expensive product and try to check out without data
    When I add 3 different random products to the cart
    Then the cart counter shows 3
    When I open the cart
    Then the cart contains exactly the selected products
    When I remove the most expensive product from the cart
    Then the cart counter shows 2
    And only the most expensive product was removed
    When I continue the checkout without customer information
    Then I see the checkout error "Error: First Name is required"
    And I stay on the customer information step
    And the cart counter shows 2

  @normal
  Scenario Outline: Every required checkout field is validated
    Given I have a product in the cart
    When I check out with first name "<first name>", last name "<last name>" and postal code "<postal code>"
    Then I see the checkout error "<error>"
    And I stay on the customer information step

    @TC-UI-08
    Examples: Missing first name
      | first name | last name | postal code | error                         |
      |            | Buyer     | 050001      | Error: First Name is required |

    @TC-UI-09
    Examples: Missing last name
      | first name | last name | postal code | error                        |
      | Test       |           | 050001      | Error: Last Name is required |

    @TC-UI-10
    Examples: Missing postal code
      | first name | last name | postal code | error                          |
      | Test       | Buyer     |             | Error: Postal Code is required |

  @TC-UI-11 @KnownDefect @critical @allure.issue:BUG-UI-01
  Scenario: Checkout is blocked when the cart is empty
    When I open the cart
    Then the cart has no products
    When I try to check out with valid customer information
    Then I am not taken to the order overview
