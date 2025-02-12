var Isfirstload = false;
$(document).ready(function () {
    $('#dvCriteria').hide();

    $("#ApprovalTypeId").select2();
    $("#MainBranchLocationId").select2();
    $("#Approver1").select2();
    $("#AlterneteApprover1").select2();
    $("#Approver2").select2();
    $("#AlterneteApprover2").select2();
    $("#Approver3").select2();
    $("#AlterneteApprover3").select2();

    $("#approver1").hide();
    $("#approver2").hide();
    $("#approver3").hide();

    $('#dvApprovalCriteria').hide();

    if ($("#formManageWorkFlowApproval").length > 0) {
        $("#HierarchyLevel").trigger('change');
        $("#ApprovalTypeId").trigger('change');
    }

    $("#selectall").click(function () {
        if (this.checked) {
            $('.checkboxall').each(function () {
                $(".checkboxall").prop('checked', true);
            })
        } else {
            $('.checkboxall').each(function () {
                $(".checkboxall").prop('checked', false);
            })
        }
    });

    $("#CustomerIds").change(function () {
        var cusId = $("#CustomerIds").val();
        if (cusId == null || cusId == undefined) {
            $("#CustomerRepIds").empty();
            $("#CustomerRepIds").val('').trigger("chosen:updated");
            $("#LeaseLocationIds").empty();
            $("#LeaseLocationIds").val('').trigger("chosen:updated");
            $("#CustomerLocationIds").empty();
            $("#CustomerLocationIds").val('').trigger("chosen:updated");
            return false;
        }
        var _url = '/ManageWorkFlowApproval/GetAfeNumber';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { custId: cusId },
            success: function (res) {
                if (res.Code == 200 && res.Data != undefined) {
                    if (res.Data.ListOfCustomerForeman != undefined && res.Data.ListOfCustomerForeman != null) {
                        $("#CustomerRepIds").empty();
                        if (res.Data.ListOfCustomerForeman.length > 0) {
                            for (var i = 0; i < res.Data.ListOfCustomerForeman.length; i++) {
                                $("#CustomerRepIds").append("<option value='" + res.Data.ListOfCustomerForeman[i].Value + "'>" + res.Data.ListOfCustomerForeman[i].Text + "</option>");
                            }
                            $("#CustomerRepIds").trigger("chosen:updated");
                        }
                    }
                    if (res.Data.ListOfLeaseLocation != undefined && res.Data.ListOfLeaseLocation != null) {
                        $("#LeaseLocationIds").empty();
                        $("#CustomerLocationIds").empty();
                        if (res.Data.ListOfLeaseLocation.length > 0) {
                            for (var i = 0; i < res.Data.ListOfLeaseLocation.length; i++) {
                                $("#LeaseLocationIds").append("<option value='" + res.Data.ListOfLeaseLocation[i].Value + "'>" + res.Data.ListOfLeaseLocation[i].Text + "</option>");
                                $("#CustomerLocationIds").append("<option value='" + res.Data.ListOfLeaseLocation[i].Value + "'>" + res.Data.ListOfLeaseLocation[i].Text + "</option>");
                            }
                            $("#LeaseLocationIds").trigger("chosen:updated");
                            $("#CustomerLocationIds").trigger("chosen:updated");
                        }
                    }
                } else {
                    //toastr.error("Error while get AFE Number data", "error");
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data");*/
            }
        });
    });

});

function hideallddl() {
    $('.clsAttachtocustomerrate').hide();
    //$('.clsbranchLocation').hide();
    //$('.clsdepartment').hide();
    $('.clsbidclass').hide();
    $('.clsitemclass').hide();
    $('.clsitemcat').hide();
    $('.clsuser').hide();
    $('.clscustomer').hide();
    $('.clscustomerrep').hide();
    $('.clsjobclasstype').hide();
    $('.clsbilltype').hide();
    $('.clscustlocation').hide();
    $('.clsproject').hide();
    $('.clsbiditem').hide();
    $('.clssupervisor').hide();
    $('.clsemptitle').hide();
    $('.clsemp').hide();
    $('.clspotype').hide();
    $('.clsvendor').hide();
    $('.clspaymethod').hide();
    $('.clsLeaseLoc').hide();
    $('.clsfamt').hide();
    $('.clstamt').hide();
    $('.clsfpayinc').hide();
    $('.clstpayinc').hide();
    $('.clsassetCat').hide();
    $('.clsassetLocation').hide();
    $('.clsassetBillable').hide();
    if (Isfirstload) {
        $('#MainBranchLocationId')[0].selectedIndex = 0;
        $('#DepartmentId').empty();
        $('#DepartmentId').val('').trigger('chosen:updated');
        //$('#BidClassIds').empty();
        //$('#BidClassIds').val('').trigger('chosen:updated');
        $('#ItemClassIds').empty();
        $("#ItemClassIds").val('').trigger('chosen:updated');
        //$('#ItemCategoryIds').empty();
        //$("#ItemCategoryIds").val('').trigger('chosen:updated');
        //$('#UserIds').empty();
        //$("#UserIds").val('').trigger('chosen:updated');
        $('#CustomerIds').empty();
        $("#CustomerIds").val('').trigger('chosen:updated');
        $('#CustomerRepIds').empty();
        $("#CustomerRepIds").val('').trigger('chosen:updated');
        $('#JobClassTypeIds').empty();
        $("#JobClassTypeIds").val('').trigger('chosen:updated');
        $('#BillTypeIds').empty();
        $("#BillTypeIds").val('').trigger('chosen:updated');
        $('#CustomerLocationIds').empty();
        $("#CustomerLocationIds").val('').trigger('chosen:updated');
        $('#SupervisorIds').empty();
        $("#SupervisorIds").val('').trigger('chosen:updated');
        $('#ProjectIds').empty();
        $("#ProjectIds").val('').trigger('chosen:updated');
        $('#BidItemIds').empty();
        $("#BidItemIds").val('').trigger('chosen:updated');
        //$('#EmployeeTitleIds').empty();
        //$("#EmployeeTitleIds").val('').trigger('chosen:updated');
        //$('#EmployeeIds').empty();
        //$("#EmployeeIds").val('').trigger('chosen:updated');
        //$('#POTypeIds').empty();
        //$("#POTypeIds").val('').trigger('chosen:updated');
        //$('#VendorIds').empty();
        //$("#VendorIds").val('').trigger('chosen:updated');
        //$('#PaymentMethodIds').empty();
        //$("#PaymentMethodIds").val('').trigger('chosen:updated');
        $('#LeaseLocationIds').empty();
        $("#LeaseLocationIds").val('').trigger('chosen:updated');
        $("#FromAmount").val(0.0);
        $("#ToAmount").val(0.0);
        $("#clsfpayinc").val(0.0);
        $("#clstpayinc").val(0.0);
        //$('#AssetCategoryIds').empty();
        //$("#AssetCategoryIds").val('').trigger('chosen:updated');
        //$('#AssetLocationIds').empty();
        //$("#AssetLocationIds").val('').trigger('chosen:updated');
        //$('#BillableAssets').empty();
        //$("#BillableAssets").val('').trigger('chosen:updated');

    }
    Isfirstload = true;
}

$(document).on("change", "#ApprovalTypeId", function (e) {
    if ($("#ApprovalTypeId option:selected").text() == "Add Department") {
        $('.clsdepartment').hide();
        $('#dvCriteria').show();
        $('#dvApprovalCriteria').hide();
        //$('#dvExeuser').hide();
        //$('#dvExeuserrow').hide();

    } else {
        $('.clsdepartment').show();
        $('#dvCriteria').show();
        $('#dvApprovalCriteria').show();
        //$('#dvExeuser').show();
        //$('#dvExeuserrow').show();
    }
    if ($(this).val() == "" || $(this).val() == null) {
        $('#dvCriteria').hide();
        $('#dvApprovalCriteria').hide();
        return false;
    }

    var aptId = $(this).val();
    var _url = "/ManageWorkFlowApproval/ApprovalCriteria?approvaltypeId=" + aptId;
    $.ajax({
        url: _url,
        success: function (response) {
            if (response != null) {
                hideallddl();
                for (const [key, value] of Object.entries(response.ApprovalCriteriaList)) {
                    //if (value.CriteriaName == 'Branch Location') {
                    //    $('.clsbranchLocation').show();
                    //} 
                    //else if (value.CriteriaName == 'Department') {
                    //    $('.clsdepartment').show();
                    //}
                    //else
                    if (value.CriteriaName == 'Asset Location') {
                        $('.clsassetLocation').show();

                    }
                    else if (value.CriteriaName == 'Asset Category') {
                        $('.clsassetCat').show();

                    }
                    else if (value.CriteriaName == 'Billable Asset') {
                        $('.clsassetBillable').show();

                    }
                    else if (value.CriteriaName == 'Bid Class') {
                        $('.clsbidclass').show();

                    }
                    else if (value.CriteriaName == 'Bid Item') {
                        $('.clsbiditem').show();

                    }
                    else if (value.CriteriaName == 'Item Category') {
                        $('.clsitemcat').show();

                    }
                    else if (value.CriteriaName == 'Item Class') {
                        $('.clsitemclass').show();

                    }
                    else if (value.CriteriaName == 'User') {
                        $('.clsuser').show();

                    }
                    else if (value.CriteriaName == 'Customer') {
                        $('.clscustomer').show();

                    }
                    else if (value.CriteriaName == 'Customer Rep' || value.CriteriaName == 'Customer Representative') {
                        $('.clscustomerrep').show();

                    }
                    else if (value.CriteriaName == 'Job Class Type') {
                        $('.clsjobclasstype').show();

                    }
                    else if (value.CriteriaName == 'Customer Location') {
                        $('.clscustlocation').show();

                    }
                    else if (value.CriteriaName == 'Supervisor') {
                        $('.clssupervisor').show();

                    }
                    else if (value.CriteriaName == 'Project') {
                        $('.clsproject').show();

                    }
                    else if (value.CriteriaName == 'Employee') {
                        $('.clsemp').show();

                    }
                    else if (value.CriteriaName == 'Employee Title') {
                        $('.clsemptitle').show();

                    }
                    else if (value.CriteriaName == 'Po Type') {
                        $('.clspotype').show();

                    }
                    else if (value.CriteriaName == 'Vendor') {
                        $('.clsvendor').show();

                    }
                    else if (value.CriteriaName == 'Payment Method') {
                        $('.clspaymethod').show();

                    }
                    else if (value.CriteriaName == 'Location') {
                        $('.clsLeaseLoc').show();

                    }
                    else if (value.CriteriaName == 'Amount') {
                        $('.clsfamt').show();
                        $('.clstamt').show();

                    }
                    else if (value.CriteriaName == 'Billing Type') {
                        $('.clsbilltype').show();
                    }
                    else if (value.CriteriaName == 'Attach to Customer Rate') {
                        $('.clsAttachtocustomerrate').show();
                    }
                    else if (value.CriteriaName == 'Pay Increase') {
                        $('.clsfpayinc').show();
                        $('.clstpayinc').show();
                    }
                    //console.log(key, value);
                }
                if (response.ApprovalCriteriaList.length == 0) {
                    $('#dvCriteria').hide();

                } else if (response.ApprovalCriteriaList.length == 1 && response.ApprovalCriteriaList[0].CriteriaName.toLowerCase() == "branch location") {
                    $('#dvCriteria').hide();
                } else if (response.ApprovalCriteriaList.length == 2 && response.ApprovalCriteriaList[0].CriteriaName.toLowerCase() == "branch location" && response.ApprovalCriteriaList[1].CriteriaName.toLowerCase() == "department") {
                    $('#dvCriteria').hide();
                }
                $('#dvApprovalCriteria').show();
                //toastr.success(response.Message, "Success");
            }
        },
        error: function (jqXHR) {
            toastr.error("Internal server error", "Error");
        },
        complete: function (jqXHR, status) {
        }
    });

});

$(document).on("change", "#HierarchyLevel", function (e) {
    if ($(this).val() == "1") {
        $("#approver1").show();
        $("#approver2").hide();
        $("#approver3").hide();
    } else if ($(this).val() == "2") {
        $("#approver1").show();
        $("#approver2").show();
        $("#approver3").hide();
    } else if ($(this).val() == "3") {
        $("#approver1").show();
        $("#approver2").show();
        $("#approver3").show();
    } else {
        $("#approver1").hide();
        $("#approver2").hide();
        $("#approver3").hide();

    }
});

$(document).on("submit", "#formManageWorkFlowApproval", function (e) {
    WFARValidation();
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
                toastr.success(res.Message, "Success");
                //setTimeout(function () {
                window.location.href = "/ManageWorkFlowApproval/Index";
                //}, 3000)
            } else if (res.Code == 208) {
                toastr.info(res.Message, "Info");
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

function WFARValidation() {

    $("#formManageWorkFlowApproval").validate({
        ignore: "",
        rules: {
            ApprovalTypeId: { required: true },
            HierarchyLevel: { required: true },
            Approver1: { required: true },
            AlterneteApprover1: { required: true },
            MainBranchLocationId: { required: true },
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
                $('#nav-tab a[href="#' + jQuery(validator.errorList[0].element).closest(".tab-pane").attr('id') + '"]').tab('show');  //As I understood that will focus on the second tab which has an error
            }
        },
    });
}

$(document).on("change", "#MainBranchLocationId", function (e) {
    if ($("#MainBranchLocationId").val() == '' || $("#MainBranchLocationId").val() == undefined) {
        $("#DepartmentId").empty();
        $("#DepartmentId").val('').trigger("chosen:updated");
        $("#SupervisorIds").empty();
        $("#SupervisorIds").val('').trigger("chosen:updated");
        $("#BillTypeIds").empty();
        $("#BillTypeIds").val('').trigger("chosen:updated");
        $("#JobClassTypeIds").empty();
        $("#JobClassTypeIds").val('').trigger("chosen:updated");
        $("#CustomerIds").empty();
        $("#CustomerIds").val('').trigger("chosen:updated");
        $("#ItemClassIds").empty();
        $("#ItemClassIds").val('').trigger("chosen:updated");
        $('.BranchLocationId').val('');

        return;
    }

    $('.BranchLocationId').val($("#MainBranchLocationId").val());
    var mbranchLocationId = $("#MainBranchLocationId").val();
    var _url = '/ManageWorkFlowApproval/GetBranchMappingData';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { branchLocationId: mbranchLocationId },
        success: function (response) {
            if (response.Code == 200) {
                $("#DepartmentId").empty();
                if (response.Data != undefined && response.Data.ListOfDepartment.length > 0) {
                    for (var i = 0; i < response.Data.ListOfDepartment.length; i++) {
                        $("#DepartmentId").append("<option value='" + response.Data.ListOfDepartment[i].Value + "'>" + response.Data.ListOfDepartment[i].Text + "</option>");
                    }
                    $("#DepartmentId").trigger("chosen:updated");
                } else {
                    $("#DepartmentId").val('').trigger("chosen:updated");
                }
                $("#SupervisorIds").empty();
                if (response.Data != undefined && response.Data.ListOfSupervisor.length > 0) {
                    for (var i = 0; i < response.Data.ListOfSupervisor.length; i++) {
                        $("#SupervisorIds").append("<option value='" + response.Data.ListOfSupervisor[i].Value + "'>" + response.Data.ListOfSupervisor[i].Text + "</option>");
                    }
                    $("#SupervisorIds").trigger("chosen:updated");
                } else {
                    $("#SupervisorIds").val('').trigger("chosen:updated");
                }

                $("#BillTypeIds").empty();
                if (response.Data != undefined && response.Data.ListOfBillType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfBillType.length; i++) {
                        $("#BillTypeIds").append("<option value='" + response.Data.ListOfBillType[i].Value + "'>" + response.Data.ListOfBillType[i].Text + "</option>");
                    }
                    $("#BillTypeIds").trigger("chosen:updated");

                } else {
                    $("#BillTypeIds").val('').trigger("chosen:updated");
                }
                $("#JobClassTypeIds").empty();
                if (response.Data != undefined && response.Data.ListOfJobClassType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfJobClassType.length; i++) {
                        $("#JobClassTypeIds").append("<option data-tax='" + response.Data.ListOfJobClassType[i].IsTaxable + "' value='" + response.Data.ListOfJobClassType[i].Value + "'>" + response.Data.ListOfJobClassType[i].Text + "</option>");
                    }
                    $("#JobClassTypeIds").trigger("chosen:updated");

                } else {
                    $("#JobClassTypeIds").val('').trigger("chosen:updated");
                }
                $("#CustomerIds").empty();
                if (response.Data != undefined && response.Data.ListOfCustomer.length > 0) {
                    for (var i = 0; i < response.Data.ListOfCustomer.length; i++) {
                        $("#CustomerIds").append("<option value='" + response.Data.ListOfCustomer[i].Value + "'>" + response.Data.ListOfCustomer[i].Text + "</option>");
                    }
                    $("#CustomerIds").trigger("chosen:updated");
                } else {
                    $("#CustomerIds").val('').trigger("chosen:updated");
                }
                $("#ItemClassIds").empty();
                if (response.Data != undefined && response.Data.ListOfItemClass.length > 0) {
                    for (var i = 0; i < response.Data.ListOfItemClass.length; i++) {
                        $("#ItemClassIds").append("<option value='" + response.Data.ListOfItemClass[i].Value + "'>" + response.Data.ListOfItemClass[i].Text + "</option>");
                    }
                    $("#ItemClassIds").trigger("chosen:updated");

                } else {
                    $("#ItemClassIds").val('').trigger("chosen:updated");
                }

            } else {
                //toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });

});

////$(document).on("change", "#BranchLocationId", function (e) {

////    if ($("#BranchLocationId").val() == '' || $("#BranchLocationId").val() == undefined) {
////        ////$("#DepartmentId").empty();
////        ////$("#DepartmentId").append("<option value>-- Select --</option>");
////        $("#SupervisorId").empty();
////        $("#SupervisorId").append("<option value>-- Select --</option>");
////        $("#BillTypeId").empty();
////        $("#BillTypeId").append("<option value>-- Select --</option>");
////        $("#JobClassTypeId").empty();
////        $("#JobClassTypeId").append("<option value>-- Select --</option>");
////        $("#CustomerId").empty();
////        $("#CustomerId").append("<option value>-- Select --</option>");
////        return;
////    }

////    var branchLocationId = $("#BranchLocationId").val();
////    var _url = '/ManageWorkFlowApproval/GetBranchMappingData';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { branchLocationId: branchLocationId },
////        success: function (response) {
////            if (response.Code == 200) {

////                ////$("#DepartmentId").empty();
////                ////$("#DepartmentId").append("<option value>-- Select --</option>");
////                ////if (response.Data.ListOfDepartment.length > 0) {
////                ////    for (var i = 0; i < response.Data.ListOfDepartment.length; i++) {
////                ////        $("#DepartmentId").append("<option value='" + response.Data.ListOfDepartment[i].Value + "'>" + response.Data.ListOfDepartment[i].Text + "</option>");
////                ////    }
////                ////}

////                $("#SupervisorId").empty();
////                $("#SupervisorId").append("<option value>-- Select --</option>");
////                if (response.Data.ListOfSupervisor.length > 0) {
////                    for (var i = 0; i < response.Data.ListOfSupervisor.length; i++) {
////                        $("#SupervisorId").append("<option value='" + response.Data.ListOfSupervisor[i].Value + "'>" + response.Data.ListOfSupervisor[i].Text + "</option>");
////                    }
////                }

////                $("#BillTypeId").empty();
////                $("#BillTypeId").append("<option value>-- Select --</option>");
////                if (response.Data.ListOfBillType.length > 0) {
////                    for (var i = 0; i < response.Data.ListOfBillType.length; i++) {
////                        $("#BillTypeId").append("<option value='" + response.Data.ListOfBillType[i].Value + "'>" + response.Data.ListOfBillType[i].Text + "</option>");
////                    }
////                }

////                $("#JobClassTypeId").empty();
////                $("#JobClassTypeId").append("<option value>-- Select --</option>");
////                if (response.Data.ListOfJobClassType.length > 0) {
////                    for (var i = 0; i < response.Data.ListOfJobClassType.length; i++) {
////                        $("#JobClassTypeId").append("<option data-tax='" + response.Data.ListOfJobClassType[i].IsTaxable + "' value='" + response.Data.ListOfJobClassType[i].Value + "'>" + response.Data.ListOfJobClassType[i].Text + "</option>");
////                    }
////                }
////                $("#CustomerId").empty();
////                $("#CustomerId").append("<option value>-- Select --</option>");
////                if (response.Data.ListOfCustomer.length > 0) {
////                    for (var i = 0; i < response.Data.ListOfCustomer.length; i++) {
////                        $("#CustomerId").append("<option value='" + response.Data.ListOfCustomer[i].Value + "'>" + response.Data.ListOfCustomer[i].Text + "</option>");
////                    }
////                }

////            } else {
////                //toastr.error("Error while get AFE Number data", "error");
////            }
////        },
////        error: function () {
////            /*toastr.error("Error while inserting data");*/
////        }
////    });

////});


$(document).on("change", "#DepartmentId", function (e) {
    var deptIds = $("#DepartmentId").val();
    //if (deptIds == null || deptIds == "") {
    //    //$("#exemptedUsers").html("");
    //    return;
    //}

    var _url = '/ManageWorkFlowApproval/GetDeparmtnetsUsersData';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { deptIds: deptIds },
        success: function (response) {
            $("#exemptedUsers").html("");
            $("#exemptedUsers").html(response);
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
});

$(document).on("change", "#BillTypeIds", function (e) {
    wfprojectList();
    var selectedTexts = $(this).find(":selected").map(function () {
        return $(this).text();
    }).get().join(", ");
    if (selectedTexts != undefined && (selectedTexts.includes("Bid") || selectedTexts.includes("ChangeOrder"))) {

        $(".clsproject").show();
        $(".clsbidclass").show();
        $(".clsbiditem").show();

    }
    else {
        $('#ProjectIds').empty();
        $("#ProjectIds").val('').trigger('chosen:updated');
        $('#BidClassIds').empty();
        $("#BidClassIds").val('').trigger('chosen:updated');
        $('#BidItemIds').empty();
        $("#BidItemIds").val('').trigger('chosen:updated');
        $(".clsproject").hide();
        $(".clsbidclass").hide();
        $(".clsbiditem").hide();
    }

});

//$("#BillTypeId").trigger("change");


$(document).on("change", "#ProjectIds", function (e) {
    if ($(this).val() == '' || $(this).val() == undefined) {
        $("#BidClassIds").empty();
        $("#BidClassIds").trigger("chosen:updated");
        $("#BidItemIds").empty();
        $("#BidItemIds").trigger("chosen:updated");

        return;
    }

    var _url = '/ManageWorkFlowApproval/FillProjectBidClassDdl';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { projectId: $(this).val() },
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#BidClassIds").empty();
                $("#BidItemIds").empty();
                $("#BidItemIds").trigger("chosen:updated");
                if (response.Data.ListOfBidClass.length > 0) {
                    for (var i = 0; i < response.Data.ListOfBidClass.length; i++) {
                        $("#BidClassIds").append("<option value='" + response.Data.ListOfBidClass[i].Value + "'>" + response.Data.ListOfBidClass[i].Text + "</option>");
                    }
                }
                $("#BidClassIds").trigger("chosen:updated");
            } else {
                $("#BidClassIds").empty();
                $("#BidClassIds").trigger("chosen:updated");
                $("#BidItemIds").empty();
                $("#BidItemIds").trigger("chosen:updated");
            }
        },
        error: function () {
        }
    });


});


$(document).on("change", "#BidClassIds", function (e) {
    if ($(this).val() == '' || $(this).val() == undefined) {
        $("#BidItemIds").empty();
        $("#BidItemIds").trigger("chosen:updated");
        return;
    }
    var _url = '/ManageWorkFlowApproval/FillProjectBidItemDdl';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { projectId: $("#ProjectIds").val(), projectBidClassId: $(this).val() },
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#BidItemIds").empty();
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#BidItemIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                }
                $("#BidItemIds").trigger("chosen:updated");
            }
            else {
                $("#BidItemIds").empty();
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });
});

function wfprojectList() {
    var cusId = $("#CustomerIds").val();
    if (cusId == undefined || cusId == "") {
        //toastr.error("Please select Customer", "error");
        return;
    }
    var type = ['B'];
    var selectedTexts = $("#BillTypeIds").find(":selected").map(function () {
        return $(this).text();
    }).get().join(", ");
    if (selectedTexts.includes("ChangeOrder")) {
        type.push('C');
    }
    var _url = '/ManageWorkFlowApproval/FillProject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, type: type },
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#ProjectIds").empty();
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#ProjectIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                }
                $("#ProjectIds").trigger("chosen:updated");
            }
            else {
                $("#ProjectIds").empty();
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });
}