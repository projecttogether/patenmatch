describe("Navigation", () => {
  it("should navigate to the organizations page", () => {
    // Start from the index page
    cy.visit("http://localhost:3000/")

    // Find a link with an href attribute containing "organizations" and click it
    cy.get('a[href*="organizations"]').first().click()

    // The new url should include "/organizations"
    cy.url().should("include", "/organizations")

    // The new page should contain an h1 with "Community"
    cy.get("h2").contains("Community")
  })
})
