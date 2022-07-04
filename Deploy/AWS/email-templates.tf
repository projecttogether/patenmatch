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

resource "aws_ses_template" "confirm-email-ua" {
  name = "confirm-email-ua"
  subject = "Buddyapp: Confirm your request" // TODO
  html = file("${path.module}/EmailTemplates/confirm-email.ua.html")
  text = file("${path.module}/EmailTemplates/confirm-email.ua.txt")
}

##################################################################################

resource "aws_ses_template" "match-result-de" {
  name = "match-result-de"
  subject = "Buddyapp: Neue Anfrage eines Mentees für Euer Patenprogramm" // TODO
  html = file("${path.module}/EmailTemplates/match-result.de.html")
  text = file("${path.module}/EmailTemplates/match-result.de.txt")
}

resource "aws_ses_template" "match-result-en" {
  name = "match-result-en"
  subject = "Buddyapp: insert english here" // TODO
  html = file("${path.module}/EmailTemplates/match-result.en.html")
  text = file("${path.module}/EmailTemplates/match-result.en.txt")
}

resource "aws_ses_template" "match-result-ua" {
  name = "match-result-ua"
  subject = "Buddyapp: insert ukranian here" // TODO
  html = file("${path.module}/EmailTemplates/match-result.ua.html")
  text = file("${path.module}/EmailTemplates/match-result.ua.txt")
}
