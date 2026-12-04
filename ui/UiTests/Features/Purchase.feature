@UI
Feature: Dynamic product selection and purchase
  As a Swag Labs customer
  I want to buy products and get a consistent order total
  So that I am charged exactly the price of my products plus tax

  Background:
    Given I am logged in as the standard user

  @TC-UI-05 @TC-UI-06 @Smoke @blocker
  Scenario: Buy the cheapest and the most expensive product
    When I sort the catalog by "Price (low to high)"
    Then the catalog is sorted by price in ascending order
    When I add the cheapest product to the cart
    And I add the most expensive product to the cart
    Then the cart counter shows 2
    When I check out with valid customer information
    Then the overview lists exactly the selected products
    And the item total equals the sum of the selected product prices
    And the item total plus tax equals the total
    When I finish the purchase
    Then I see the order confirmation "Thank you for your order!"
    And the cart is empty
