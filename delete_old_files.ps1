# Run from the CropManagement folder (where the .sln is) AFTER copying the files
Remove-Item -LiteralPath 'CropManagement.PLAreasAdminControllersRolesController.cs' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLAreasAdminViewsRolesCreate.cshtml' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLAreasAdminViewsRolesDetails.cshtml' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLAreasAdminViewsRolesIndex.cshtml' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLViewsAccountForgotPassword.cshtml' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLViewsAccountRegister.cshtml' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLViewsApprovalsMyRequests.cshtml' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLViewsShared_Layout.cshtml.css' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLwwwrootcssagrichain.css' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLwwwrootcssapp-components.css' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLwwwrootcssapp-shell.css' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLwwwrootcsssite.css' -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath 'CropManagement.PLwwwrootjssite.js' -Force -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force 'CropManagement.PL\Views\Account\NotUsedNow' -ErrorAction SilentlyContinue
