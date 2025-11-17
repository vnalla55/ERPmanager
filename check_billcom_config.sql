-- Check current Bill.com configuration settings
SELECT SettingOption, Value, ModifiedDate
FROM Setting
WHERE SettingOption LIKE 'BDC%'
   OR SettingOption LIKE '%Bill%'
ORDER BY SettingOption;
