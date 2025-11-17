SELECT SettingOption, Value
FROM Setting
WHERE SettingOption LIKE 'BDC%'
ORDER BY SettingOption;
