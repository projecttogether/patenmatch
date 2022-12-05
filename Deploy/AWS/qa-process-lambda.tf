#
# The resources in this file create a AWS lambda function that calls the QA process launch endpoint
# periodically to run the process without manual admin interaction.
#

data "archive_file" "qa-process-script" {
  type = "zip"
  source_dir = "${path.module}/../../Tools/qa-process-launcher"
  output_path = "${path.module}/.terraform/archive_files/qa-process-launcher.zip"
  depends_on = [
    null_resource.qa-process-install
  ]
}

resource "null_resource" "qa-process-install" {
  triggers = {
    updated_at = timestamp()
  }

  provisioner "local-exec" {
    command = <<EOF
      yarn
      EOF
    working_dir = "${path.module}/../../Tools/qa-process-launcher"
  }
}

resource "aws_lambda_function" "qa-process-launcher" {
  filename = data.archive_file.qa-process-script.output_path
  function_name = "${var.prj_prefix}-qa-process-launcher"
  role = aws_iam_role.qa-process-lambda.arn
  handler = "index.handler"
  runtime = "nodejs16.x"
  timeout = 60
  source_code_hash = filebase64sha256(data.archive_file.qa-process-script.output_path)

  environment {
    variables = {
      "API_KEY" = "${var.api_key}"
    }
  }
}

resource "aws_cloudwatch_event_rule" "qa-process-schedule" {
  name = "${var.prj_prefix}-qa-process-schedule"
  description = "Run QA process periodically"
  schedule_expression = "rate(1 day)"
}

resource "aws_cloudwatch_event_target" "qa-process-schedule-lambda" {
  rule = aws_cloudwatch_event_rule.qa-process-schedule.name
  arn = aws_lambda_function.qa-process-launcher.arn
}

resource "aws_lambda_permission" "qa-process-allow-run-lambda" {
  statement_id = "${var.prj_prefix}-allow-execution-from-cloudwatch"
  action = "lambda:InvokeFunction"
  function_name = aws_lambda_function.qa-process-launcher.function_name
  principal = "events.amazonaws.com"
}
