resource "aws_ses_template" "confirm-email-de" {
  name = "confirm-email-de"
  subject = "Buddyapp: Bestätige deine Anfrage" // TODO
  html = file("${path.module}/EmailTemplates/confirm-email.de.html")
  text = file("${path.module}/EmailTemplates/confirm-email.de.txt")
}

resource "aws_ses_template" "confirm-email-en" {
  name = "confirm-email-en"
  subject = "Buddyapp: Confirm your request" // TODO
  html = file("${path.module}/EmailTemplates/confirm-email.en.html")
  text = file("${path.module}/EmailTemplates/confirm-email.en.txt")
}

resource "aws_ses_template" "match-result-de" {
  name = "match-result-de"
  subject = "Buddyapp: Neue Anfrage eines Mentees für Euer Patenprogramm" // TODO
  html = file("${path.module}/EmailTemplates/match-result.de.html")
  text = file("${path.module}/EmailTemplates/match-result.de.txt")
}
