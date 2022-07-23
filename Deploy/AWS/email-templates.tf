resource "aws_ses_template" "confirm-email-de" {
  name = "${var.prj_prefix}-confirm-email-de"
  subject = "[Patenmatch] Bestätige deine Anfrage für einen Paten / eine Patin"
  html = file("${path.module}/EmailTemplates/confirm-email.de.html")
  text = file("${path.module}/EmailTemplates/confirm-email.de.txt")
}

resource "aws_ses_template" "confirm-email-en" {
  name = "${var.prj_prefix}-confirm-email-en"
  subject = "[Patenmatch] Please confirm your request for a peer"
  html = file("${path.module}/EmailTemplates/confirm-email.en.html")
  text = file("${path.module}/EmailTemplates/confirm-email.en.txt")
}

resource "aws_ses_template" "confirm-email-ua" {
  name = "${var.prj_prefix}-confirm-email-ua"
  subject = "[Patenmatch] Будь ласка, підтвердіть свій запит на отримання наставницької допомоги" // TODO
  html = file("${path.module}/EmailTemplates/confirm-email.ua.html")
  text = file("${path.module}/EmailTemplates/confirm-email.ua.txt")
}

resource "aws_ses_template" "confirm-email-ar" {
  name = "${var.prj_prefix}-confirm-email-ar"
  subject = "[Patenmatch] يرجى تأكيد طلبك للحصول على مرافق"
  html = file("${path.module}/EmailTemplates/confirm-email.ar.html")
  text = file("${path.module}/EmailTemplates/confirm-email.ar.txt")
}

##################################################################################

resource "aws_ses_template" "match-result-de" {
  name = "${var.prj_prefix}-match-result-de"
  subject = "[Patenmatch] Neue Anfrage eines Mentees für Euer Patenprogramm"
  html = file("${path.module}/EmailTemplates/match-result.de.html")
  text = file("${path.module}/EmailTemplates/match-result.de.txt")
}
