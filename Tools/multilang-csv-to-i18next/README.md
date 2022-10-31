# multilang-csv-to-i18next
A tool that converts a multilang CSV file into the i18next format.

## Usage
```
Options:
  --version           Show version number                              [boolean]
  --csv               Multilingual CSV file path             [string] [required]
  --out-base-path     Base directory to create the translation files in
                                                             [string] [required]
  --name              Name (namespace) of the translation file
                                                             [string] [required]
  --string-id-column  Name of the column containing the string id
                                                 [string] [default: "String ID"]
  --help              Show help                                        [boolean]
```

## Global installation
You can install the tool globally by executing the following in this directory:

```shell
yarn global add $(pwd)
```

You can then use the `multilang-csv-to-i18next` command via the command line.
