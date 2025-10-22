var index = 0;
var assignAssetsIds = [];
var firstTimeLoad = true;
$(document).ready(function () {
    const $dropdown = $('#BranchLocationIds');
    $dropdown.select2({
        placeholder: "Select Branch Location(s)",
        width: 'resolve'
    });
    const selectedValues = JSON.parse($dropdown.attr('data-selected-values') || '[]');
    if (Array.isArray(selectedValues) && selectedValues.length > 0) {
        $dropdown.val(selectedValues).trigger('change.select2');
    }
    setTimeout(function () {
        $dropdown.trigger("change");
    }, 100);

    $(document).on("submit", "#formResetUserPassword", function (e) {
        ResetUserPasswordValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#ResetPasswordPopUp").modal('hide');
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    if ($('#formUser #ID').val() == '00000000-0000-0000-0000-000000000000') {
        HideSaveButton();
    }

    $("#userRoles").removeClass("ignore");
    $("#UserName").removeClass("ignore");

    $("#btnNext").click(function () {
        if ($('#parentHorizontalTab .resp-tab-active').text() == "EMPLOYEE INFOEMPLOYEE INFO") {
            //$("#userRoles").addClass("ignore");
            //$("#UserName").addClass("ignore");
            //$("#userRoles").val(1);
            UserValidation();
            let form = $('#formUser');
            if (!form.valid()) {
                return false;
            }
            else {
                //$("#userRoles").val(null);
                //$(".error").css("display", "none");
                $('#parentHorizontalTab .resp-tab-active').next('li').trigger('click');
                HideSaveButton();
            }
        } else if (($('#parentHorizontalTab .resp-tab-active').text() == "PAYROLLPAYROLL")) {
            $("#RegularError").hide();
            $(".RegularPayTypeError").hide();
            $(".RegularPayRateError").hide();
            if ($('input[name="RegularPayType"]:checked').length === 0) {
                $("#RegularError").show();
                $(".RegularPayTypeError").show();
                return false;
            } else {
                var selectedPayRateInput = $('input[name="RegularPayType"]:checked').closest('tr').find('input[type="number"]');
                if (selectedPayRateInput.val() === "" || selectedPayRateInput.val() < 0) {
                    $("#RegularError").show();
                    $(".RegularPayRateError").show();
                    return false;
                }
            }
            $('#parentHorizontalTab .resp-tab-active').next('li').trigger('click');
            HideSaveButton();
        }
        else {
            $('#parentHorizontalTab .resp-tab-active').next('li').trigger('click');
            HideSaveButton();
        }
    });

    $("#btnPrev").click(function () {
        $('#parentHorizontalTab .resp-tab-active').prev('li').trigger('click');
        HideSaveButton();
    });

    $("#parentHorizontalTab ul li").click(function () {
        if ($('#formUser #ID').val() == '00000000-0000-0000-0000-000000000000') {
            HideSaveButton();
        }
    });

    $(document).on("click", "#btnAssignAsset", function (e) {
        $("#AssignAssets").modal('show');
        var Id = $("#ID").val();
        var _url = '/User/AddAssets';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { userId: Id, assignAssetIds: assignAssetsIds },
            success: function (result) {
                $("#AssignAssets .modal-body").html('');
                $("#AssignAssets .modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    $(document).on("click", "#assignButton", function (e) {
        if ($("input:checkbox[name='selectedAssets']:checked").length <= 0) {
            toastr.info("Please select atleast one asset.", "Validation");
            return;
        }

        // Loop through each checked checkbox
        $("input:checkbox[name='selectedAssets']:checked").each(function () {
            var row = $(this).closest("tr"); // Get the row for each selected asset

            // Get asset details from the selected row
            var assetId = row.find("td:eq(1)").text();
            var description = row.find("td:eq(2)").text();
            var year = row.find("td:eq(3)").text();
            var make = row.find("td:eq(4)").text();
            var model = row.find("td:eq(5)").text();
            var serial = row.find("td:eq(6)").text();
            var quantity = row.find("td:eq(7)").text();
            var totalCost = row.find("td:eq(8)").text();
            var id = row.find(".assignAssetId").val();

            // Append the selected asset to the background table
            var newRow = "<tr>" +
                "<td><a class='pointer' target='_blank' href='/manageasset/edit?assetId=" + id + "'>" + assetId + "</a></td>" +
                "<td>" + description + "</td>" +
                "<td>" + year + "</td>" +
                "<td>" + make + "</td>" +
                "<td>" + model + "</td>" +
                "<td>" + serial + "</td>" +
                "<td class='text-right'>" + quantity + "</td>" +
                "<td class='text-right'>" + totalCost + "</td>" +
                "<td class='text-center'></td>" +
                "<input type='hidden' value=" + id + ">" +
                "</tr>";
            assignAssetsIds.push(id);
            $("#tblAsset tbody").append(newRow);
        });

        $('#AssignAssets').modal('hide');
    });

    $(document).on("change", "#StateId", function (e) {
        var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CountyId").empty();
                    $("#CountyId").append("<option value>-- Select --</option>");
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
                else {
                    $("#CountyId").empty();
                    $("#CountyId").append("<option value>-- Select --</option>");
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#CountyId", function (e) {
        var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
                else {
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });


    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formUser'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $(".multireadonly").css({ "pointer-events": "none" });
        $("#btnAddDocument").css({ "pointer-events": "none" });
        $("#btnExort").css({ "pointer-events": "none" });
        $("#btnAddSystem").css({ "pointer-events": "none" });
        $("#btnAssignAsset").css({ "pointer-events": "none" });
        $("#btnAddPerformanceReview").css({ "pointer-events": "none" });

        $("#tblDocument").css({ "pointer-events": "none" });
        $("#tblUserSysyrem").css({ "pointer-events": "none" });
        $("#tblAsset").css({ "pointer-events": "none" });
        $("#tblPerformance").css({ "pointer-events": "none" });

        $('button').prop('disabled', false);
    }

    $(function () {
        $('#datetimepicker1').datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });

    $(".ddlBranch").select2();
    if ($("#ID").val() == "00000000-0000-0000-0000-000000000000") {
        $("#Password").addClass("txtPassword");
    }
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $('#btnClearFilter').click(function () {
        $('#SearchText').val('');
        $("#RoleId").val($("#RoleId option:first").val());
        window.location.href = "/User/Index?searchText=&roleId=0";
    });

    $("#RoleId").change(function () {
        SearchUser();
    });

    //$(document).on("submit", "#formUser", function (e) {
    //    UserValidation();
    //    e.preventDefault();

    //    //////// Payroll Setting ////////////
    //    //var Option1CustomerIds = $("#Options1CustomersIds").val() != undefined && $("#Options1CustomersIds").val() != '' ? $("#Options1CustomersIds").val().toString().split(',') : '';
    //    //$('#opt1CustIds').val(Option1CustomerIds.join(','));
    //    $("#RegularError").hide();
    //    $(".RegularPayTypeError").hide();
    //    $(".RegularPayRateError").hide();
    //    var form = $(this);
    //    form.ajaxSubmit({
    //        beforeSubmit: function (arr, $form, options) {
    //            if (!form.valid()) {
    //                return false;
    //            }
    //            else {
    //                if ($('input[name="RegularPayType"]:checked').length === 0) {
    //                    $("#RegularError").show();
    //                    $(".RegularPayTypeError").show();
    //                    return false;
    //                } else {
    //                    var selectedPayRateInput = $('input[name="RegularPayType"]:checked').closest('tr').find('input[type="number"]');
    //                    if (selectedPayRateInput.val() === "" || selectedPayRateInput.val() < 0) {
    //                        $("#RegularError").show();
    //                        $(".RegularPayRateError").show();
    //                        return false;
    //                    } else {
    //                        for (var i = 0; i < assignAssetsIds.length; i++) {
    //                            arr.push({ name: "AssignAssetsIds[" + i + "]", value: assignAssetsIds[i], type: " Guid" });
    //                        }
    //                    }
    //                }
    //                return true;
    //            }
    //        },
    //        success: function (res) {
    //            if (res.Code == 200) {
    //                window.location.href = "/Employee/Index";
    //            } else if (res.Code == 400) {
    //                toastr.info(res.Message, "Validation");
    //            }
    //            else {
    //                toastr.error(res.Message, "Error");
    //            }
    //        },
    //        Errors: function () {
    //            toastr.error("Server get error response.", "Error");
    //        }
    //    });
    //    return false;
    //});

    function ValidateEmployeeForm () {
        if ($('#parentHorizontalTab .resp-tab-active').text() == "EMPLOYEE INFOEMPLOYEE INFO") {
            //$("#userRoles").addClass("ignore");
            //$("#UserName").addClass("ignore");
            //$("#userRoles").val(1);
            UserValidation();
            let form = $('#formUser');
            if (!form.valid()) {
                return false;
            }
            else {
                //$("#userRoles").val(null);
                //$(".error").css("display", "none");
                //$('#parentHorizontalTab .resp-tab-active').next('li').trigger('click');
                //HideSaveButton();
                return true;
            }
        } else if (($('#parentHorizontalTab .resp-tab-active').text() == "PAYROLLPAYROLL")) {
            $("#RegularError").hide();
            $(".RegularPayTypeError").hide();
            $(".RegularPayRateError").hide();

            UserValidation();
            let form = $('#formUser');
            if (!form.valid()) {
                return false;
            }

            if ($('input[name="RegularPayType"]:checked').length === 0) {
                $("#RegularError").show();
                $(".RegularPayTypeError").show();
                return false;
            } else {
                var selectedPayRateInput = $('input[name="RegularPayType"]:checked').closest('tr').find('input[type="number"]');
                if (selectedPayRateInput.val() === "" || selectedPayRateInput.val() < 0) {
                    $("#RegularError").show();
                    $(".RegularPayRateError").show();
                    return false;
                } else {
                    return true;
                }
            }
            //$('#parentHorizontalTab .resp-tab-active').next('li').trigger('click');
            //HideSaveButton();
        }
        else {
            //$('#parentHorizontalTab .resp-tab-active').next('li').trigger('click');
            //HideSaveButton();
            UserValidation();
            let form = $('#formUser');
            if (!form.valid()) {
                return false;
            }
            return true;
        }
    }

    $(document).on("submit", "#formUser", function (e) {
        e.preventDefault();
        let isValid = ValidateEmployeeForm();
        if (!isValid) {
            return false;
        }
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr) {
                const branchIdVal = $("#branchIdHidden").val() || $("input[name='BranchLocationId']").val();

                if (branchIdVal) {
                    arr.push({ name: "BranchLocationId", value: parseInt(branchIdVal) });
                }

                return true;
            },
            success: function (res) {
                if (res.Code === 200) {
                    // Show success or info message
                    if (res.Message && res.Message.includes("already assigned")) {
                        toastr.info(res.Message);
                    } else {
                        toastr.success(res.Message || "Saved successfully.");
                    }

                    const branchId = $("#branchIdHidden").val();
                    setTimeout(function () {
                        window.location.href = "/branchlocation/branchuserlist?branchid=" + branchId;
                    }, 1500); // wait to let the user read message
                } else {
                    toastr.error(res.Message || "Error");
                }
            },
            error: function () {
                toastr.error("Server error during Save.");
            }
        });

        return false;
    });

    $(document).on("submit", "#formUserCreate", function (e) {
        UserValidations();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    if ($('#formUserCreate #ID').val() == '00000000-0000-0000-0000-000000000000') {
                        window.location.href = "/User/Index";
                    }
                    else {
                        toastr.success(res.Message, "Success");
                        assignAssetsIds = [];
                    }
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });

    $(document).on("submit", "#formDocument", function (e) {
        UserDocValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    var skillsSelect = document.getElementById("DocumentTypeId");
                    var selectedText = skillsSelect.options[skillsSelect.selectedIndex].text;
                    arr.push({ name: "DocumentTypeName", value: selectedText, type: "string" });
                    return true;
                }
            },
            success: function (result) {
                if (index != -1) {
                    if (index == 0) {
                        $("#tblDocument > tbody > tr").eq(0).remove();
                        $("#tblDocument > tbody").prepend(result);
                    }
                    else {
                        $("#tblDocument tr").eq(index).remove();
                        $('#tblDocument > tbody > tr').eq(index - 1).after(result);
                    }
                }
                else {
                    $('#tblDocument > tbody').append(result);
                }
                $("#addDocument").modal('hide');

            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formSystems", function (e) {
        UserSystemValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (result) {
                $('#tblUserSysyrem').append(result);
                $("#addSystem").modal('hide');
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    function UserSystemValidation() {
        $("#formSystems").validate({
            rules: {
                SoftwareName: { required: true },
                SoftwareLocation: { required: true },
                UserName: { required: true },
                Password: { required: true },
                AccessLevel: { required: true }
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error');
            },
            unhighlight: function (element) {
                $(element).closest('.form-group').removeClass('has-error');
            },
            errorPlacement: function (error, element) {
                if (element.parent('.input-group').length) {
                    error.insertAfter(element.parent());
                } else {
                    error.insertAfter(element);
                }
            }
        });
    }

    function UserDocValidation() {
        $("#formDocument").validate({
            rules: {
                DocumentTypeName: { required: true },
                DocumentTypeId: { required: true },
                IssueDate: { required: true },
                ExpirationDate: { required: true },
                CertificateFile: { required: true }
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error');
            },
            unhighlight: function (element) {
                $(element).closest('.form-group').removeClass('has-error');
            },
            errorPlacement: function (error, element) {
                if (element.parent('.input-group').length) {
                    error.insertAfter(element.parent());
                } else {
                    error.insertAfter(element);
                }
            }
        });
    }

    function UserValidation() {
        $.validator.addMethod("noSpace", function (value, element) {
            return value.indexOf(" ") === -1;
        }, "No spaces allowed in the username.");

        $.validator.addMethod('regex', function (value, element, param) {
            return this.optional(element) ||
                value.match(typeof param == 'string' ? new RegExp(param) : param);
        }, 'Please enter Valid Phone number.');

        $.validator.addMethod('regexes', function (value, element, param) {
            return this.optional(element) ||
                value.match(typeof param == 'string' ? new RegExp(param) : param);
        }, 'Please enter valid zipcode like 00000-0000.');

        $("#formUser").validate({
            // ignore: ':hidden:not("#userRoles")',
            //ignore: ':hidden:not(.chzn-done)',
            //ignore: $('#userRoles > option: selected').length == 0 ? false: true,
            ignore: ".ignore",
            rules: {
                Status: { required: true },
                FirstName: { required: true, maxlength: 50 },
                LastName: { required: true, maxlength: 50 },
                EmailId: { required: true, email: true },
                BranchLocationIds: { required: true },
                IsContractor: { required: true },
                userRoles: { required: true },
                EmployeeTitleId: { required: true },
                DepartmentIds: { required: true },
                SupervisorId: { required: true },
                AsignedToIds: { required: true },
                EmployeeID: { maxlength: 50 },
                UserName: { required: true, noSpace: true, maxlength: 50 },
                PhoneNumber: { regex: "^[0-9]{10}$", maxlength: 10 },
                ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
                PayScheduleId: { required: true },
                NoOfHoursWeek: { required: true },
                EmployeeTitleId: { required: true },
                DepartmentIds: { required: true },
                SupervisorId: { required: true },
                AsignedToIds: { required: true },
                NoOfHoursDay: { required: true }
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error');
            },
            unhighlight: function (element) {
                $(element).closest('.form-group').removeClass('has-error');
            },
            errorPlacement: function (error, element) {
                if (element.parent('.input-group').length) {
                    error.insertAfter(element.parent());
                } else {
                    error.insertAfter(element);
                }
            },
            invalidHandler: function (event, validator) {
                if (validator.errorList.length) {
                    $('ul.resp-tabs-list > li[aria-controls=' + $(validator.errorList[0].element).closest(".resp-tab-content").attr("aria-labelledby") + ']').click()
                }
            },
        });

        jQuery.validator.addClassRules('txtPassword', {
            required: true,
            minlength: 3,
            maxlength: 50
        });
        jQuery.validator.addClassRules('userRoles', {
            required: true
        });

        jQuery.validator.addClassRules('IsEmailRequired', {
            required: true
        });
    }

    function UserValidations() {
        $.validator.addMethod('regex', function (value, element, param) {
            return this.optional(element) ||
                value.match(typeof param == 'string' ? new RegExp(param) : param);
        }, 'Please enter Valid Phone number.');
        $("#formUserCreate").validate({
            // ignore: ':hidden:not("#userRoles")',
            //ignore: ':hidden:not(.chzn-done)',
            //ignore: $('#userRoles > option: selected').length == 0 ? false: true,
            ignore: ".ignore",
            rules: {
                Status: { required: true },
                FirstName: { required: true, maxlength: 50 },
                LastName: { required: true, maxlength: 50 },
                EmailId: { required: true, email: true },
                userRoles: { required: true },
                //UserName: { required: true, maxlength: 50 },
                PhoneNumber: { regex: "^[0-9]{10}$", maxlength: 10 },
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error');
            },
            unhighlight: function (element) {
                $(element).closest('.form-group').removeClass('has-error');
            },
            errorPlacement: function (error, element) {
                if (element.parent('.input-group').length) {
                    error.insertAfter(element.parent());
                } else {
                    error.insertAfter(element);
                }
            },
            invalidHandler: function (event, validator) {
                if (validator.errorList.length) {
                    $('ul.resp-tabs-list > li[aria-controls=' + $(validator.errorList[0].element).closest(".resp-tab-content").attr("aria-labelledby") + ']').click()
                }
            },
        });

        jQuery.validator.addClassRules('txtPassword', {
            required: true,
            minlength: 3,
            maxlength: 50
        });
        jQuery.validator.addClassRules('userRoles', {
            required: true
        });

        jQuery.validator.addClassRules('IsEmailRequired', {
            required: true
        });
    }

    //function EmployeeInfoValidation() {
    //    $("#formUser").validate({
    //        ignore: "",
    //        rules: {
    //            Status: { required: true },
    //            FirstName: { required: true, maxlength: 50 },
    //            LastName: { required: true, maxlength: 50 },
    //            EmailId: { required: true, email: true },
    //            BranchLocationIds: { required: true },
    //            IsContractor: { required: true }
    //        },
    //        highlight: function (element) {
    //            $(element).closest('.form-group').addClass('has-error');
    //        },
    //        unhighlight: function (element) {
    //            $(element).closest('.form-group').removeClass('has-error');
    //        },
    //        errorPlacement: function (error, element) {
    //            if (element.parent('.input-group').length) {
    //                error.insertAfter(element.parent());
    //            } else {
    //                error.insertAfter(element);
    //            }
    //        }
    //    });
    //}

    //function UserManagementValidation() {
    //    $("#formUser").validate({
    //        ignore: "",
    //        rules: {
    //            userRoles: { required: true },
    //            UserName: { required: true }
    //        },
    //        highlight: function (element) {
    //            $(element).closest('.form-group').addClass('has-error');
    //        },
    //        unhighlight: function (element) {
    //            $(element).closest('.form-group').removeClass('has-error');
    //        },
    //        errorPlacement: function (error, element) {
    //            if (element.parent('.input-group').length) {
    //                error.insertAfter(element.parent());
    //            } else {
    //                error.insertAfter(element);
    //            }
    //        }
    //    });
    //}



    $(function () {
        $('#dtpHireDate, #dtpTerminationDate, #dtpExpirationDate').datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });

    $('#btnAddCertificate').click(function () {
        //here validation rem.
        if ($('#CertificateFile')[0].files.length === 0) {
            toastr.info("Certificate File Required");
            $('#CertificateFile').focus();
            return false;
        }

        var expirationDate = $('#ExpirationDate').val();
        if (expirationDate != undefined && expirationDate == '') {
            toastr.info("Select or enter Expiration Date!");
            $('#ExpirationDate').focus();
            return;
        }

        var formData = new FormData();
        formData.append('CertificateFile', $('#CertificateFile')[0].files[0]);
        formData.append("ExpirationDate", $('#ExpirationDate').val());

        var _url = '/User/AddCertificate';
        $.ajax({
            url: _url,
            type: 'POST',
            data: formData,
            processData: false,  // tell jQuery not to process the data
            contentType: false,  // tell jQuery not to set contentType
            success: function (result) {
                $('#tblUserCertificate').append(result);
                $('#formUser #CertificateFile').val('');
                $('#ExpirationDate').val('');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });

    $("#tblUserCertificate").on('click', '.certificate-row-remove', function (e) {
        if (confirm('Are you sure ?')) {
            var whichtr = $(this).closest("tr");
            whichtr.remove();
        }
    });

    //$("#userRoles").change(function () {
    //    var selectedOptionText = $("#userRoles option:selected").last().text().trim();
    //    if (selectedOptionText == "Employee") {
    //        $('#AdditionalFieldsForEmployee').show();
    //    }
    //    else {
    //        $('#AdditionalFieldsForEmployee').hide();
    //        $('#IsContractor').val('');
    //        $('#EmployeeTitleId').val(0);
    //        $('#FieldClerkId').val(0);
    //        $('#BillingRate').val(0);
    //        $('#BilingRateOvertime').val(0);
    //        $('#YardRate').val(0);
    //        $('#PayrollRate').val(0);
    //        $('#HireDate').val('');
    //        $('#TerminationDate').val('');
    //        $('#IsRehireable').val('');
    //        $('#TruckAssociated').val('');
    //        $('#Note').val('');
    //        $('#userAssets').val('');
    //        $("#tblUserCertificate").find("tr:gt(0)").remove();
    //    }
    //});

    $('#deleteUserRecord').click(function (event) {
        if (confirm('Are you sure, you want to delete ?')) {
            var Id = $("#hdnIdValue").val();
            if (Id == undefined || Id == '') {
                return;
            }
            var _url = "/User/Delete?Id=" + Id;
            $.ajax({
                url: _url,
                success: function (response) {
                    toastr.success(response.message, "Success");
                    window.location.href = "/User/Index";
                },
                error: function (jqXHR) {
                    toastr.error("Internal server error", "Error");
                },
                complete: function (jqXHR, status) {
                }
            });
        }
    });

    if ($("#formUser").length > 0) {
        $('#userRoles').trigger('change');
    }



    $('#btnAddSystem').click(function () {
        var userId = $("#ID").val();
        var _url = '/User/AddSystem';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { id: userId },
            success: function (result) {
                $("#addSystem").modal('show');
                $("#addSystem .modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });

    $('#btnAddDocument').click(function () {
        var userId = $("#ID").val();
        index = -1;
        var _url = '/User/AddDocument';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { id: userId },
            success: function (result) {
                $("#addDocument").modal('show');
                $(".modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });

    $(document).on("click", "#btnExort", function () {
        var Id = $('#ID').val();
        var _url = '/User/MyExportAction?Id=' + Id;
        window.location.href = _url;
    });



    $('.SupplementWagesDiv').hide();
    $('.divId_1').hide();
    $('.divId_2').hide();

    $(document).on("change", "#Options1CustomersIds", function (e) {

        if ($(this).val() != null && $(this).val().length > 0) {
            var _url = '/User/FillCustomerRepIdsDdl?customerIds=' + $(this).val();
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#Options3CustomerRepresentativesIds").empty();
                        $("#Options3CustomerRepresentativesIds").append("<option value='-1'>-- All --</option>");
                        if (response.Data.length > 0) {
                            for (var i = 0; i < response.Data.length; i++) {
                                $("#Options3CustomerRepresentativesIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                            }
                            $('#Options3CustomerRepresentativesIds').trigger('chosen:updated');
                        }


                        $("#Options4CustomerRepresentativesIds").empty();
                        $("#Options4CustomerRepresentativesIds").append("<option value='-1'>-- All --</option>");
                        if (response.Data.length > 0) {
                            for (var i = 0; i < response.Data.length; i++) {
                                $("#Options4CustomerRepresentativesIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                            }
                            $('#Options4CustomerRepresentativesIds').trigger('chosen:updated');
                        }

                    }
                    //$CustomerIdOrVendorIds
                    //$("#CustomerIdOrVendorIds").multiselect('refresh');
                },
                error: function () {
                    //NotifyMsg("An error has occured!!!", "danger");
                }
            });
        } else {
            $("#Options3CustomerRepresentativesIds").empty();
            $('#Options3CustomerRepresentativesIds').trigger('chosen:updated');

            $("#Options4CustomerRepresentativesIds").empty();
            $('#Options4CustomerRepresentativesIds').trigger('chosen:updated');

        }
    });

    $(document).on("change", "#Options2CustomersIds", function (e) {

        if ($(this).val() != null && $(this).val().length > 0) {
            var _url = '/User/FillCustomerRepIdsDdl?customerIds=' + $(this).val();
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {

                        $("#Options4CustomerRepresentativesIds").empty();
                        $("#Options4CustomerRepresentativesIds").append("<option value='-1'>-- All --</option>");
                        if (response.Data.length > 0) {
                            for (var i = 0; i < response.Data.length; i++) {
                                $("#Options4CustomerRepresentativesIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                            }
                            $('#Options4CustomerRepresentativesIds').trigger('chosen:updated');
                        }

                    }
                    //$CustomerIdOrVendorIds
                    //$("#CustomerIdOrVendorIds").multiselect('refresh');
                },
                error: function () {
                    //NotifyMsg("An error has occured!!!", "danger");
                }
            });
        } else {

            $("#Options4CustomerRepresentativesIds").empty();
            $('#Options4CustomerRepresentativesIds').trigger('chosen:updated');

        }
    });

    //////////////////////////////////////// New Code ////////////////////////////////////////////////

    ////////////////////////////// SALARY ///////////////////////////////////

    ////$('#NoOfHoursDay').change(function () {
    ////    var NoofDay = parseFloat($(this).val());
    ////    if (NoofDay != null && NoofDay > 0) {
    ////        var rate = parseFloat($('.HourlyRaterp').val());
    ////        var HourlyRate = rate * NoofDay;
    ////        $('.DayRaterp').val(HourlyRate.toFixed(2));
    ////        var dayrate = parseFloat($('.HourlyRaterp').val()) * NoofDay;
    ////        $('.DayRaterp').val(dayrate != "" ? dayrate.toFixed(2) : 0);
    ////    }
    ////});

    ////$('#NoOfHoursWeek').change(function () {
    ////    var NoofWeek = parseFloat($(this).val());
    ////    if (NoofWeek != null && NoofWeek > 0) {

    ////        var salrate = $('#SalaryPayRate').val() != "" ? $('#SalaryPayRate').val() : 0;
    ////        var calcrate = parseFloat(salrate) / 52;
    ////        var HourlyRate = calcrate / NoofWeek;

    ////        $('.HourlyRaterp').val(HourlyRate.toFixed(2));
    ////        $('.HourlyContractrp').val(HourlyRate.toFixed(2));
    ////        $('.DayRaterp').val(parseFloat($('.HourlyRaterp').val() != "" ? $('.HourlyRaterp').val() : 0) * NoofWeek);

    ////        var Hourylrate = $('#HourlyPayRate').val() != "" ? $('#HourlyPayRate').val() : 0;
    ////        var salaryrate = Hourylrate * 52 * NoofWeek;
    ////        $('.SalaryRaterp').val(salaryrate);

    ////        var dayrate = HourlyRate * $('#NoOfHoursDay').val() != "" ? $('#NoOfHoursDay').val() : 0;
    ////        $('.DayRaterp').val(dayrate != "" ? dayrate.toFixed(2) : 0);
    ////    }
    ////});

    $('#SalaryPayRate').change(function () {
        var SalaryPayRate = parseFloat($(this).val());
        if (SalaryPayRate != null && SalaryPayRate > 0) {

            var NoofHoursWeek = parseFloat($('#NoOfHoursWeek').val() != "" ? $('#NoOfHoursWeek').val() : 0);
            var calcrate = SalaryPayRate / 52;
            var HourlyRate = calcrate / NoofHoursWeek;

            $('.HourlyRaterp').val(HourlyRate.toFixed(2));
            $('.HourlyContractrp').val(HourlyRate.toFixed(2));

            var dayRate = parseFloat($('.HourlyRaterp').val() != "" ? $('.HourlyRaterp').val() : 0) * parseFloat($('#NoOfHoursDay').val() != "" ? $('#NoOfHoursDay').val() : 0);
            $('.DayRaterp').val(dayRate != "" ? dayRate : 0);
        }
    });

    /////////////////////////////// SALARY END ////////////////////////////////////

    ////$('#NoOfHoursDay').change(function () {
    ////    var NoofDay = parseFloat($(this).val());
    ////    if (NoofDay != null && NoofDay > 0) {
    ////        var rate = parseFloat($('.rpHourlyRate').val());
    ////        var HourlyRate = rate * NoofDay;
    ////        $('.rpDayRate').val(HourlyRate.toFixed(2));
    ////        var dayrate = parseFloat($('.rpHourlyRate').val()) * NoofDay;
    ////        $('.rpDayRate').val(dayrate.toFixed(2));
    ////    }
    ////});

    $('#DayRatePayRate').change(function () {
        var dayrate = parseFloat($(this).val());
        var HourlyRate = dayrate / parseFloat($('#NoOfHoursDay').val() != "" ? $('#NoOfHoursDay').val() : 0);
        $('.HourlyRaterp').val(HourlyRate.toFixed(2));
        $('.HourlyContractrp').val(HourlyRate.toFixed(2));
        var salaryrate = HourlyRate * 52 * parseFloat($('#NoOfHoursWeek').val());
        $('.SalaryRaterp').val(salaryrate);
    });

    $('#HourlyPayRate').change(function () {
        var Hourylrate = $(this).val();
        $('.HourlyContractrp').val(Hourylrate);
        var salaryrate = Hourylrate * 52 * parseFloat($('#NoOfHoursWeek').val());
        $('.SalaryRaterp').val(salaryrate);
        var datrate = Hourylrate * parseFloat($('#NoOfHoursDay').val() != "" ? $('#NoOfHoursDay').val() : 0);
        $('.DayRaterp').val(datrate.toFixed(2));
        $("#SupplementalWagesPayRate").val((parseFloat(Hourylrate) * parseFloat($('.otRate').val())).toFixed(2));
    });

    $('#HourlyContractPayRate').change(function () {
        var Hourylrate = $(this).val();
        $('.HourlyRaterp').val(Hourylrate);
        var salaryrate = Hourylrate * 52 * parseFloat($('#NoOfHoursWeek').val());
        $('.SalaryRaterp').val(salaryrate);
        var datrate = Hourylrate * parseFloat($('#NoOfHoursDay').val() != "" ? $('#NoOfHoursDay').val() : 0);
        $('.DayRaterp').val(datrate.toFixed(2));
    });

    $('.otRate').change(function () {
        var otrate = $(this).val();
        var rate = parseFloat($('#HourlyPayRate').val()) * parseFloat(otrate).toFixed(2);
        $('#SupplementalWagesPayRate').val(rate.toFixed(2));
    });

    ////$('.supwagerate').change(function () {
    ////    //var supwagerate = $(this).val();
    ////    var rate = parseFloat($('.otRate').val()) * parseFloat($('#HourlyPayRate').val()).toFixed(2);
    ////    $('#SupplementalWagesPayRate').val(rate.toFixed(2));
    ////});

    if ($("input[name='RegularPayType']:checked").val() == 1) {
        $(".rpSalaryRate").removeAttr('readonly');
        $('.rpHourlyRate').val(0);
        $('.rpHourlyContract').val(0);
        $('.rpDayRate').val(0);
    } else if ($("input[name='RegularPayType']:checked").val() == 2) {
        $(".SupplementWagesDiv").show();
        $(".rpHourlyRate").removeAttr('readonly');
        $(".rpSalaryRate").val(0);
        $('.rpDayRate').val(0);
        $('.rpHourlyContract').val(0);

    } else if ($("input[name='RegularPayType']:checked").val() == 3) {
        $(".rpDayRate").removeAttr('readonly');
        $('.rpHourlyRate').val(0);
        $('.rpHourlyContract').val(0);
        $(".rpSalaryRate").val(0);
    } else if ($("input[name='RegularPayType']:checked").val() == 4) {
        $(".rpHourlyContract").removeAttr('readonly');
        $(".rpSalaryRate").val(0);
        $('.rpDayRate').val(0);
        $('.rpHourlyRate').val(0);
    }
    //////////////////////////// New Code End //////////////////////////////////

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#grdUser").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("User Name", ColumnName)) {
            grid.showColumn("UserName");
        }
        else {
            grid.hideColumn("UserName");
        }
        if (findValueInArray("Full Name", ColumnName)) {
            grid.showColumn("FullName");
        }
        else {
            grid.hideColumn("FullName");
        }
        if (findValueInArray("Role", ColumnName)) {
            grid.showColumn("RoleIds");
        }
        else {
            grid.hideColumn("RoleIds");
        }
        if (findValueInArray("Phone Number", ColumnName)) {
            grid.showColumn("PhoneNumber");
        }
        else {
            grid.hideColumn("PhoneNumber");
        }
        if (findValueInArray("Email Id", ColumnName)) {
            grid.showColumn("EmailId");
        }
        else {
            grid.hideColumn("EmailId");
        }
        if (findValueInArray("Last LogIn", ColumnName)) {
            grid.showColumn("StrLastLogInTime");
        }
        else {
            grid.hideColumn("StrLastLogInTime");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("StatusText");
        }
        else {
            grid.hideColumn("StatusText");
        }
    });
    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#grdUser').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });


    EmailValidation();
    $('#IsEnable').change(function () {
        EmailValidation();
    });

    $(document).on("change", "#BranchLocationIds", function (e) {

        if ($("#BranchLocationIds").val() == '' || $("#BranchLocationIds").val() == undefined) {
            $("#AsignedToIds").empty();
            // Refresh the Chosen plugin
            $("#AsignedToIds").trigger("chosen:updated");

            $("#DepartmentIds").empty();
            $("#DepartmentIds").append("<option value>-- Select --</option>");
            $("#SupervisorId").empty();
            $("#SupervisorId").append("<option value>-- Select --</option>");
            return;
        }

        var BranchLocationIds = $("#BranchLocationIds").val();
        var _url = '/Employee/GetBranchMappingData';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { branchLocationIdss: BranchLocationIds },
            success: function (response) {
                if (response.Code == 200) {
                    $("#AsignedToIds").empty();
                    if (response.Data.ListOfAssignedTo.length > 0) {
                        for (var i = 0; i < response.Data.ListOfAssignedTo.length; i++) {
                            $("#AsignedToIds").append("<option value='" + response.Data.ListOfAssignedTo[i].Value + "'>" + response.Data.ListOfAssignedTo[i].Text + "</option>");
                        }
                    }
                    // Refresh the Chosen plugin
                    $("#AsignedToIds").trigger("chosen:updated");

                    $("#DepartmentIds").empty();
                    $("#DepartmentIds").append("<option value>-- Select --</option>");
                    if (response.Data.ListOfDepartment.length > 0) {
                        for (var i = 0; i < response.Data.ListOfDepartment.length; i++) {
                            $("#DepartmentIds").append("<option value='" + response.Data.ListOfDepartment[i].Value + "'>" + response.Data.ListOfDepartment[i].Text + "</option>");
                        }
                    }

                    $("#SupervisorId").empty();
                    $("#SupervisorId").append("<option value>-- Select --</option>");
                    if (response.Data.ListOfSupervisor.length > 0) {
                        for (var i = 0; i < response.Data.ListOfSupervisor.length; i++) {
                            $("#SupervisorId").append("<option value='" + response.Data.ListOfSupervisor[i].Value + "'>" + response.Data.ListOfSupervisor[i].Text + "</option>");
                        }
                    }
                    if (firstTimeLoad) {
                        const deptId = $('#Hidden_DepartmentId').val();
                        const supId = $('#Hidden_SupervisorId').val();
                        var assignedToRaw = $('#Hidden_AssignedToIds').val();
                        var assignedToIds = assignedToRaw ? assignedToRaw.split(',') : [];

                        if (deptId) $('#DepartmentIds').val(deptId).trigger('change');
                        if (supId) $('#SupervisorId').val(supId).trigger('change');
                        if (assignedToIds.length > 0) {
                            $('#AsignedToIds').val(assignedToIds).trigger('change');
                            $('#AsignedToIds').trigger('chosen:updated');
                        }
                        const $dropdown2 = $('#DepartmentIds');
                        $dropdown2.select2({
                            placeholder: "Select Department(s)",
                            width: 'resolve'
                        });
                        const selectedValues2 = JSON.parse($dropdown2.attr('data-selected-values') || '[]');
                        if (Array.isArray(selectedValues2) && selectedValues2.length > 0) {
                            $dropdown2.val(selectedValues2).trigger('change.select2');
                        }
                        setTimeout(function () {
                            $dropdown2.trigger("change");
                        }, 100);
                        firstTimeLoad = false;
                    }
                } else {
                    //toastr.error("Error while get AFE Number data", "error");
                }
            },
            error: function () {

            }
        });

    });

//    $(document).on("change", "#SelectedEmployeeIds", function () {
//        var selectedEmployeeIds = $(this).val() || [];
//        var branchId = $("#branchIdHidden").val();

//        if (selectedEmployeeIds.length > 0 && branchId && branchId !== "0") {
//            $.ajax({
//                url: '/BranchLocation/AssignEmployeesToBranch',
//                type: 'POST',
//                contentType: "application/json",
//                data: JSON.stringify({
//                    BranchId: parseInt(branchId),
//                    EmployeeIds: selectedEmployeeIds
//                }),
//                success: function (res) {
//                    if (res && res.Code === 200) {
//                        toastr.success("Employee(s) assigned to branch successfully.");
//                        ReloadBranchUserGrid(branchId);
//                    } else {
//                        toastr.error(res.Message || "Assignment failed.");
//                    }
//                },
//                error: function () {
//                    toastr.error("Something went wrong.");
//                }
//            });
//        } else {
//            toastr.warning("Please select valid branch and employee(s).");
//        }
//    });
});

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#grdUser").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {
        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/User/ActivateUsers',
                    data: { ids: idSArr, },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            CommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            CommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            CommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one User.", "Validation");
    }
}

function AllEmployeeApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#grdEmp").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {
        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/Employee/ActivateEmployee',
                    data: { uidS: idSArr, },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            $('#grdEmp').data('kendoGrid').dataSource.read();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            $('#grdEmp').data('kendoGrid').dataSource.read();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            $('#grdEmp').data('kendoGrid').dataSource.read();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one User.", "Validation");
    }
}

function gridLoadHideColumn() {
    var _url = '/User/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#grdUser").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                newOrder.unshift({ ColumnName: 'Select' });
                var grid = $("#grdUser").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === "Select" || this.title === "Select") {
                                grid.reorderColumn(0, this); // Move "select" to index 0
                            } else {
                                if (this.field === field.ColumnName) {
                                    grid.reorderColumn(i, this);
                                }
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}

function ReloadBranchUserGrid(branchId) {
    var grid = $("#BranchUserGrid").data("kendoGrid");
    if (grid) {
        grid.dataSource.read({ BranchId: branchId });
    }
}
function gridSaveColumn() {

    var grid = $("#grdUser").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/User/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}

function gridSaveColumnEmployee() {

    var grid = $("#grdEmp").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/Employee/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
$("#columname").selectpicker({
    liveSearch: true
});

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}

function EditDocument(that) {
    var userId = $("#ID").val();
    var documentId = $(that).closest("tr").find(".certificateId").val();
    index = $(that).closest('tr').index();

    var object = {
        CertificateMappingId: $(that).closest("tr").find(".certificateId").val(),
        DisplayName: $(that).closest("tr").find(".DisplayName").val(),
        DocumentTypeId: $(that).closest("tr").find(".DocumentTypeId").val(),
        IssueDate: $(that).closest("tr").find(".IssueDate").val(),
        ExpirationDate: $(that).closest("tr").find(".ExpirationDate").val(),
        Comments: $(that).closest("tr").find(".Comments").val()
    }
    var _url = '/User/AddDocument';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { userCertificate: object },
        success: function (result) {
            $("#addDocument").modal('show');
            $(".modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });

    //    var _url = '/User/AddDocument';
    //    $.ajax({
    //        url: _url,
    //        type: 'POST',
    //        data: { id: userId, documentId: documentId },
    //        success: function (result) {
    //            $("#addDocument").modal('show');
    //            $(".modal-body").html(result);
    //        },
    //        error: function (jqXHR) {
    //        },
    //        complete: function (jqXHR, status) {
    //        }
    //    });
}

function RemoveRow(that) {
    $(that).closest('tr').remove();
};

$(function () {
    $('#IsCommission,#IsBonus').on('change', function () {
        var Commission = $('#IsCommission').is(":checked");
        if (Commission) {
            $('.divId_1').show();
        }
        else {
            $(".divId_1").find('input[type="text"],input[type="date"],input[type="number"]').val('');
            $(".divId_1").find('input[type="radio"]').prop('checked', false);
            $(".divId_1").find('select').val('');
            $(".divId_1").find('input[type="checkbox"]').prop('checked', false)
            $('.divId_1').hide();
        }
        var Bonus = $('#IsBonus').is(":checked");
        if (Bonus) {
            $('.divId_2').show();
        }
        else {
            $(".divId_2").find('input[type="text"],input[type="date"],input[type="number"]').val('');
            $(".divId_2").find('input[type="radio"]').prop('checked', false);
            $(".divId_2").find('select').val('');
            $(".divId_2").find('input[type="checkbox"]').prop('checked', false)
            $('.divId_2').hide();
        }
    });
});

$(function () {
    $('.rpt').on('change', function () {
        if ($('#NoOfHoursWeek').val() == "" || $('#NoOfHoursDay').val() == "") {
            toastr.error("Please enter weelky and daily rate hours.", "Error");
            $(this).prop('checked', false);
            return;
        }

        var salary = $('.Salary').is(':checked');
        if (salary) {
            $(".rpSalaryRate").removeAttr('readonly');
            $("#SupplementalWagesPayRate").val('0.00');
            $('.SupplementWagesDiv').hide();
            $(".rpHourlyRate,.rpDayRate,.rpHourlyContract").attr('readonly', 'readonly');
            $(".rpSalaryRate,.rpHourlyRate,.rpDayRate,.rpHourlyContract").val('0.00');
        }

        var Hourly = $('.Hourly').is(':checked');
        if (Hourly) {
            $(".rpHourlyRate").removeAttr('readonly');
            $('.SupplementWagesDiv').show();
            $("#SupplementalWagesPayRate").val((parseFloat($(".rpHourlyRate").val()) * parseFloat($(".otRate").val())).toFixed(2));

            $(".rpSalaryRate,.rpDayRate,.rpHourlyContract").attr('readonly', 'readonly');

            $(".rpHourlyRate,.rpSalaryRate,.rpDayRate,.rpHourlyContract").val('0.00');
        }

        var DayRate = $('.DayRate').is(':checked');
        if (DayRate) {
            $(".rpDayRate").removeAttr('readonly');
            $("#SupplementalWagesPayRate").val('0.00');
            $('.SupplementWagesDiv').hide();

            $(".rpSalaryRate,.rpHourlyRate,.rpHourlyContract").attr('readonly', 'readonly');
            $(".rpDayRate,.rpSalaryRate,.rpHourlyRate,.rpHourlyContract").val('0.00');
        }

        var HourlyContract = $('.HourlyContract').is(':checked');
        if (HourlyContract) {
            $(".rpHourlyContract").removeAttr('readonly');
            $("#SupplementalWagesPayRate").val('0.00');
            $('.SupplementWagesDiv').hide();

            $(".rpSalaryRate,.rpHourlyRate,.rpDayRate").attr('readonly', 'readonly');
            $(".rpHourlyContract,.rpSalaryRate,.rpHourlyRate,.rpDayRate").val('0.00');

        }

    });
});

$(function () {
    $('.PayType_1').on('change', function () {
        $(".PayRate_1").val('0.0');
    });
});

$(function () {
    $('.PayType_2').on('change', function () {
        $(".PayRate_2").val('0.0');
    });
});

$(function () {
    $('.TotalInvoicePrice,.ByItem,.ProfitMargin').on('change', function () {
        //PayType
        //PayType_1
        var PayRate1 = $(".PayRate_1").val();
        var PayRate2 = $(".PayRate_2").val();

        //var PayType1 = $(".PayType_1").val();
        //var PayType2 = $(".PayType_2").val();

        var TotalInvoicePrice = $('.TotalInvoicePrice').is(':checked');
        if (TotalInvoicePrice) {
            var Tr = $(this).closest('tr');
            var TR1 = $(this).closest('tr').next('tr');

            $(Tr).find('input[type="text"],input[type="date"],input[type="number"]').removeAttr('disabled');
            $(Tr).find('input[type="radio"]').removeAttr('disabled');
            $(Tr).find('select').removeAttr('disabled');
            $(Tr).find('input[type="checkbox"]').removeAttr('disabled');

            $(TR1).find('input[type="text"],input[type="date"],input[type="number"]').val('');
            //$(TR1).find('input[type="radio"]').prop('checked', false);
            $(TR1).find('select').val('');
            $(TR1).find('input[type="checkbox"]').prop('checked', false);

            $(TR1).find('input[type="text"],input[type="date"],input[type="number"]').attr("disabled", true);
            $(TR1).find('input[type="radio"]').attr("disabled", true);
            $(TR1).find('select').attr("disabled", true);
            $(TR1).find('input[type="checkbox"]').attr("disabled", true);

            var TR2 = $(this).closest('tr').next('tr').next('tr');

            $(TR2).find('input[type="text"],input[type="date"],input[type="number"]').val('');
            //$(TR2).find('input[type="radio"]').prop('checked', false);
            $(TR2).find('select').val('');
            $(TR2).find('input[type="checkbox"]').prop('checked', false);

            $(TR2).find('input[type="text"],input[type="date"],input[type="number"]').attr("disabled", true);
            $(TR2).find('input[type="radio"]').attr("disabled", true);
            $(TR2).find('select').attr("disabled", true);
            $(TR2).find('input[type="checkbox"]').attr("disabled", true);

            $(".TotalInvoicePrice,.ByItem,.ProfitMargin,.PayType_1,.PayType_2,.PayRate_1,.PayRate_2").removeAttr('disabled');
            $(".PayRate_1").val(PayRate1);
            $(".PayRate_2").val(PayRate2);

            //$('.PayType_1').val(PayType1)
            //$('.PayType_2').val(PayType2)
        }
        var ByItem = $('.ByItem').is(':checked');
        if (ByItem) {
            var Tr = $(this).closest('tr');
            var TR1 = $(this).closest('tr').next('tr');

            $(Tr).find('input[type="text"],input[type="date"],input[type="number"]').removeAttr('disabled');
            $(Tr).find('input[type="radio"]').removeAttr('disabled');
            $(Tr).find('select').removeAttr('disabled');
            $(Tr).find('input[type="checkbox"]').removeAttr('disabled');

            $(TR1).find('input[type="text"],input[type="date"],input[type="number"]').val('');
            //$(TR1).find('input[type="radio"]').prop('checked', false);
            $(TR1).find('select').val('');
            $(TR1).find('input[type="checkbox"]').prop('checked', false);

            $(TR1).find('input[type="text"],input[type="date"],input[type="number"]').attr("disabled", true);
            $(TR1).find('input[type="radio"]').attr("disabled", true);
            $(TR1).find('select').attr("disabled", true);
            $(TR1).find('input[type="checkbox"]').attr("disabled", true);

            var tr2 = Tr.prev();
            $(tr2).find('input[type="text"],input[type="date"],input[type="number"]').val('');
            //$(tr2).find('input[type="radio"]').prop('checked', false);
            $(tr2).find('select').val('');
            $(tr2).find('input[type="checkbox"]').prop('checked', false);

            $(tr2).find('input[type="text"],input[type="date"],input[type="number"]').attr("disabled", true);
            $(tr2).find('input[type="radio"]').attr("disabled", true);
            $(tr2).find('select').attr("disabled", true);
            $(tr2).find('input[type="checkbox"]').attr("disabled", true);

            $(".TotalInvoicePrice,.ByItem,.ProfitMargin,.PayType_1,.PayType_2,.PayRate_1,.PayRate_2").removeAttr('disabled');
            $(".PayRate_1").val(PayRate1);
            $(".PayRate_2").val(PayRate2);

            //$('.PayType_1').val(PayType1)
            //$('.PayType_2').val(PayType2)

        }
        var ProfitMargin = $('.ProfitMargin').is(':checked');
        if (ProfitMargin) {

            var Tr = $(this).closest('tr');
            var TR1 = Tr.prev();

            $(Tr).find('input[type="text"],input[type="date"],input[type="number"]').removeAttr('disabled');
            $(Tr).find('input[type="radio"]').removeAttr('disabled');
            $(Tr).find('select').removeAttr('disabled');
            $(Tr).find('input[type="checkbox"]').removeAttr('disabled');

            $(TR1).find('input[type="text"],input[type="date"],input[type="number"]').val('');
            //$(TR1).find('input[type="radio"]').prop('checked', false);
            $(TR1).find('select').val('');
            $(TR1).find('input[type="checkbox"]').prop('checked', false);

            $(TR1).find('input[type="text"],input[type="date"],input[type="number"]').attr("disabled", true);
            $(TR1).find('input[type="radio"]').attr("disabled", true);
            $(TR1).find('select').attr("disabled", true);
            $(TR1).find('input[type="checkbox"]').attr("disabled", true);

            var tr2 = Tr.prev().prev();
            $(tr2).find('input[type="text"],input[type="date"],input[type="number"]').val('');
            //$(tr2).find('input[type="radio"]').prop('checked', false);
            $(tr2).find('select').val('');
            $(tr2).find('input[type="checkbox"]').prop('checked', false);

            $(tr2).find('input[type="text"],input[type="date"],input[type="number"]').attr("disabled", true);
            $(tr2).find('input[type="radio"]').attr("disabled", true);
            $(tr2).find('select').attr("disabled", true);
            $(tr2).find('input[type="checkbox"]').attr("disabled", true);

            $(".TotalInvoicePrice,.ByItem,.ProfitMargin,.PayType_1,.PayType_2,.PayRate_1,.PayRate_2").removeAttr('disabled');
            $(".PayRate_1").val(PayRate1);
            $(".PayRate_2").val(PayRate2);

            //$('.PayType_1').val(PayType1)
            //$('.PayType_2').val(PayType2)
        }
    });
});

function HideSaveButton() {
    if ($('#parentHorizontalTab .resp-tab-active').text() == "USER MANAGEMENTUSER MANAGEMENT") {
        $('#btnSave').hide();
        $('#btnPrev').hide();
        $('#btnNext').show();
    }
    else if ($('#parentHorizontalTab .resp-tab-active').text() == "EMPLOYEE INFOEMPLOYEE INFO") {
        $('#btnSave').hide();
        $('#btnPrev').hide();
        $('#btnNext').show();
    }
    else if ($('#parentHorizontalTab .resp-tab-active').text() == 'EMPLOYEE HISTORYEMPLOYEE HISTORY') {
        $('#btnNext').hide();
    }
    else {
        $('#btnSave').show();
        $('#btnPrev').show();
        $('#btnNext').show();
    }
}

function PTOVacationSickHoursValidation(that) {
    var assignHours = $(that).closest('tr').find('.AssignHours').val();
    var maxAllowedHrs = $(that).closest('tr').find('.MaxAllowedHrs').val();
    if (parseFloat(assignHours) > parseFloat(maxAllowedHrs)) {
        toastr.info('Assign Hours not gretter than Max Allowed Hours', 'Validation')
        $(that).closest('tr').find('.AssignHours').val(0);
        return;
    }
}


function UserNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/User/GetUserListUserNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function FullNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/User/GetUserListFullNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function EmailFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/User/GetUserListEmailFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PhoneNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/User/GetUserListPhoneNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function ResetPassword(id, email, fullName) {
    var _url = '/User/ResetUserPassword';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#ResetPasswordPopUp").modal('show');
            $("#ResetPasswordPopUp .modal-body").html(result);
            $("#ResetPasswordPopUp #displayUserFullName").text(email + ' (' + fullName + ')');
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function ResetUserPasswordValidation() {
    $("#formResetUserPassword").validate({
        rules: {
            NewPassword: { required: true },
            ConfirmPassword: {
                required: true,
                equalTo: "#NewPassword"
            }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}

// SuperAdmin only Grid approve /reject
function ApproveOrReject(JobTicketId, status, atype) {
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            var urls = "";
            if (atype == 1) {
                urls = '/User/ChangeApprovedStatusPR';
            } else {
                urls = '/User/ChangeApprovedStatusET';
            }
            $.ajax({
                type: "POST",
                url: urls,
                data: { IdS: JobTicketId, status: status, type: atype },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        toastr.error(res.Message, "Error");
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                    setTimeout(function () {
                        window.location.reload();
                    }, 1000);
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(JobTicketId);
            $("#statusCode").val(3);
            $('#aptype').val(atype);
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

// SuperAdmin Reason In Reject
$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }
    var atype = $('#aptype').val();

    var urls = "";
    if (atype == 1) {
        urls = '/User/ChangeApprovedStatusPR';
    } else {
        urls = '/User/ChangeApprovedStatusET';
    }

    $.ajax({
        type: "POST",
        url: urls,
        data: { IdS: IdS, status: status, type: atype, reason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                ClearCommonModal();
            } else if (res.Code == 300) {
                toastr.info(res.Message, "Info");
                ClearCommonModal();
            } else if (res.Code == 424) {
                toastr.error(res.Message, "Error");
                ClearCommonModal();
            }
            else {
                toastr.error(res.Message, "Error");
            }

            setTimeout(function () {
                window.location.reload();
            }, 1000);
        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
    $('#aptype').val('')
}

function EmailValidation() {
    if ($('#IsEnable').is(':checked')) {
        $("#EmailId").addClass('IsEmailRequired');
        $(".emaillastric").removeClass('d-none');
    } else {
        $("#EmailId").removeClass('IsEmailRequired');
        $(".emaillastric").addClass('d-none');
    }
}


function SendVerifyEmail() {
    var idSArr = [];
    var grid = $("#grdUser").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {
        if (!confirm('Are you sure, you want to activate user accounts ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/User/ActivateUsers',
                data: { ids: idSArr },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        toastr.success(res.Message, 'Success');
                        CommonGridRefresh();
                    }
                    else if (res.Code == 404) {
                        toastr.success(res.Message, "Success");
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                    $('.checkAllJTList').prop('checked', false);
                },
                error: function () {
                    console.log('error occurred.')
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else {
        toastr.info("Please select at least one User.", "Validation");
    }
}
