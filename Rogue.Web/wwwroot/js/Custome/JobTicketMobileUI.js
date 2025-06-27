deletedItems = [];
equipmentPoList = [];

$("#btnAddNewEmpMV").click(function () {
    var supId = $("#SupervisorId").val();
    //if (supId == undefined || supId == "") {
    //    toastr.info("Please select Supervisor", "Validation");
    //    return;
    //}

    var branchId = $("#BranchLocationId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        toastr.info("Please select Customer", "Validation");
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        toastr.info("Please select Job Type", "Validation");
        return;
    }

    if ($("#mobileviewjtemp .container-fluid:last .listEmployee").val() == '') {
        toastr.info("Please select employee.", "Validation");
        return;
    }
    if ($("#mobileviewjtemp .container-fluid:last .employeeTitle").val() == '') {
        toastr.info("Please select item or perdiem.", "Validation");
        return;
    }


    if ($("#mobileviewjtemp .container-fluid:last .listEmpCharges").val() == '') {
        toastr.info("Please select UOM.", "Validation");
        return;
    }
    var ItemCategories = $("#ItemClassIds").val();
    if (ItemCategories == undefined || ItemCategories == "") {
        toastr.info("Please select Item Class", "Validation");
        return;
    }
    var _url = '/JobTicket/AddEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobTicketDetailId: 0, customerId: cusId, supervisorId: supId, itemCategories: ItemCategories, branchId: branchId, isMobileUI: true },
        success: function (result) {


            $('#mobileviewjtemp').append(result);
            var that = $("#mobileviewjtemp .container-fluid:last");
            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxableMV(that, JobClassType);

            $(".listEmployee").select2();
            $(".listEmpCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

$("#btnMVAddNewEquipments").click(function () {
    /*$('#btnMVAddNewEquipments').css('pointer-events', 'none');*/
    $('#btnMVAddNewEquipments').css('pointer-events', 'unset');

    var branchId = $("#BranchLocationId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
        toastr.info("Please select Customer", "Validation");
        return;
    }

    var ItemCategories = $("#ItemClassId").val()

    //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
    //    $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
    //    toastr.info("Please select at least one Item Class.", "Validation");
    //    return;
    //}

    var billTId = $("#BillingTypeId").val();
    if (billTId == undefined || billTId == "") {
        $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
        toastr.info("Please select BillType", "Validation");
        return;
    }

    var JobClassTypeId = $("#JobClassTypeId").val();
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
        toastr.info("Please select Job Type", "Validation");
        return;
    }

    if ($("#mobileviewjtequip .container-fluid:last #EquipmentsPOListIdsMV").val() == '') {
        $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
        toastr.info("Please select purchase order and equipment.", "Validation");
        return;
    }

    $("#mobileviewjtequip .container-fluid:last #EquipmentsPOListIdsMV").css("pointer-events", "none");
    $("#mobileviewjtequip .container-fluid:last #EquipmentsPOListIdsMV").attr('readonly', true);

    SetEquipmentPoBlankItemToGridMV();
});

$("#btnAddNewMaterialMV").click(function () {
    $('#btnAddNewMaterialMV').css('pointer-events', 'none');
    /*$("#divLoading").show();*/

    var branchId = $("#BranchLocationId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*$("#divLoading").hide();*/
        $('#btnAddNewMaterialMV').css('pointer-events', 'unset');
        toastr.info("Please select Customer", "Validation");
        return;
    }

    var ItemCategories = $("#ItemClassId").val()

    //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
    //    /*$("#divLoading").hide();*/
    //    $('#btnAddNewMaterialMV').css('pointer-events', 'unset');
    //    toastr.info("Please select at least one Item Class.", "Validation");
    //    return;
    //}

    var billTId = $("#BillingTypeId").val();
    if (billTId == undefined || billTId == "") {
        $('#btnAddNewMaterialMV').css('pointer-events', 'unset');
        /*$("#divLoading").hide();*/
        toastr.info("Please select BillType", "Validation");
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    $('#btnAddNewMaterial').css('pointer-events', 'unset');
    //    $("#divLoading").hide();
    //    toastr.info("Please select Lease Location", "Validation");
    //    return;
    //}

    var JobClassTypeId = $("#JobClassTypeId").val();
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        /*$("#divLoading").hide();*/
        $('#btnAddNewMaterialMV').css('pointer-events', 'unset');
        toastr.info("Please select Job Type", "Validation");
        return;
    }

    //$("#tblEquipments tr:last #EquipmentsPOListIds").empty();
    if ($("#mobileviewjtfleet .container-fluid:last #MaterialPOListIds").val() == '' || $("#mobileviewjtfleet .container-fluid:last .itemId").val() == '') {
        $('#btnAddNewMaterialMV').css('pointer-events', 'unset');
        /*$("#divLoading").hide();*/
        toastr.info("Please select purchase order and material.", "Validation");
        return;
    }

    $("#mobileviewjtfleet .container-fluid:last #MaterialPOListIds").css("pointer-events", "none");
    $("#mobileviewjtfleet .container-fluid:last #MaterialPOListIds").attr('readonly', true);
    //$('#tblMaterial tr:last .ddllistMaterial').select2('enable', false);
    //$('#tblMaterial tr:last .ddllistMaterial').css('pointer-events', 'none');

    //if (materialPoList.length <= 0 && $("#tblMaterial tr:last #MaterialPOListIds").val() == undefined) {
    //    GetPOListMaterial();
    //}

    SetMaterialPoBlankItemToGridMV();
    /*$("#divLoading").hide();*/
});

$("#btnAddNewFleetsmv").click(function () {
    /*$('#btnMVAddNewEquipments').css('pointer-events', 'none');*/
    $('#btnAddNewFleetsmv').css('pointer-events', 'unset');

    var branchId = $("#BranchLocationId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
        toastr.info("Please select Customer", "Validation");
        return;
    }

    var ItemCategories = $("#ItemClassId").val()

    //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
    //    $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
    //    toastr.info("Please select at least one Item Class.", "Validation");
    //    return;
    //}

    var billTId = $("#BillingTypeId").val();
    if (billTId == undefined || billTId == "") {
        $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
        toastr.info("Please select BillType", "Validation");
        return;
    }

    var JobClassTypeId = $("#JobClassTypeId").val();
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
        toastr.info("Please select Job Type", "Validation");
        return;
    }

    if ($("#mobileviewjtfleet .container-fluid:last #FleetPOListIds").val() == '') {
        $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
        toastr.info("Please select purchase order and equipment.", "Validation");
        return;
    }

    $("#mobileviewjtfleet .container-fluid:last #FleetPOListIds").css("pointer-events", "none");
    $("#mobileviewjtfleet .container-fluid:last #FleetPOListIds").attr('readonly', true);

    SetFleetPoBlankItemToGridMV();
});

$("#btnAddNewHaulMV").click(function () {
    $('#btnAddNewHaulMV').css('pointer-events', 'none');
    /*$("#divLoading").show();*/

    var branchId = $("#BranchLocationId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*$("#divLoading").hide();*/
        $('#btnAddNewHaulMV').css('pointer-events', 'unset');
        toastr.info("Please select Customer", "Validation");
        return;
    }

    var ItemCategories = $("#ItemClassId").val()

    //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
    //    /*$("#divLoading").hide();*/
    //    $('#btnAddNewHaulMV').css('pointer-events', 'unset');
    //    toastr.info("Please select at least one Item Class.", "Validation");
    //    return;
    //}

    var billTId = $("#BillingTypeId").val();
    if (billTId == undefined || billTId == "") {
        $('#btnAddNewHaulMV').css('pointer-events', 'unset');
        /*$("#divLoading").hide();*/
        toastr.info("Please select BillType", "Validation");
        return;
    }

    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    $('#btnAddNewHaul').css('pointer-events', 'unset');
    //    $("#divLoading").hide();
    //    toastr.info("Please select Lease Location", "Validation");
    //    return;
    //}

    var JobClassTypeId = $("#JobClassTypeId").val();
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        /*$("#divLoading").hide();*/
        $('#btnAddNewHaulMV').css('pointer-events', 'unset');
        toastr.info("Please select Job Type", "Validation");
        return;
    }

    //$("#tblEquipments tr:last #EquipmentsPOListIds").empty();
    if ($("#mobileviewjtfleet .container-fluid:last #HaulPOListIds").val() == '' || $("#tblHaul tr:last .ddllistHaul ").val() == '') {
        $('#btnAddNewHaulMV').css('pointer-events', 'unset');
        /*$("#divLoading").hide();*/
        toastr.info("Please select purchase order and haul.", "Validation");
        return;
    }

    $("#mobileviewjtfleet .container-fluid:last #HaulPOListIds").css("pointer-events", "none");
    $("#mobileviewjtfleet .container-fluid:last #HaulPOListIds").attr('readonly', true);
    //$('#tblHaul tr:last .ddllistHaul').select2('enable', false);
    //$('#tblHaul tr:last .ddllistHaul').css('pointer-events', 'none');

    //if (haulPoList.length <= 0 && $("#tblHaul tr:last #HaulPOListIds").val() == undefined) {
    //    GetPOListHaul();
    //}

    SetHaulPoBlankItemToGridMV();
    /*$("#divLoading").hide();*/
});

$("#btnAddNewServiceMV").click(function () {
    $('#btnAddNewServiceMV').css('pointer-events', 'none');
    /*$("#divLoading").show();*/

    var branchId = $("#BranchLocationId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*$("#divLoading").hide();*/
        $('#btnAddNewServiceMV').css('pointer-events', 'unset');
        toastr.info("Please select Customer", "Validation");
        return;
    }


    //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
    //    /*$("#divLoading").hide();*/
    //    $('#btnAddNewServiceMV').css('pointer-events', 'unset');
    //    toastr.info("Please select at least one Item Class.", "Validation");
    //    return;
    //}

    var billTId = $("#BillingTypeId").val();
    if (billTId == undefined || billTId == "") {
        $('#btnAddNewServiceMV').css('pointer-events', 'unset');
        /*$("#divLoading").hide();*/
        toastr.info("Please select BillType", "Validation");
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    $('#btnAddNewService').css('pointer-events', 'unset');
    //    $("#divLoading").hide();
    //    toastr.info("Please select Lease Location", "Validation");
    //    return;
    //}

    var JobClassTypeId = $("#JobClassTypeId").val();
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        /*$("#divLoading").hide();*/
        $('#btnAddNewServiceMV').css('pointer-events', 'unset');
        toastr.info("Please select Job Type", "Validation");
        return;
    }

    //$("#tblEquipments tr:last #EquipmentsPOListIds").empty();
    if ($("#mobileviewjtservice .container-fluid:last .ServicesPOListIds").val() == '' || $("#mobileviewjtservice .container-fluid:last .ddllistService ").val() == '') {
        $('#btnAddNewServiceMV').css('pointer-events', 'unset');
        /*$("#divLoading").hide();*/
        toastr.info("Please select purchase order and Service.", "Validation");
        return;
    }

    $("#mobileviewjtservice .container-fluid:last .ServicesPOListIds").css("pointer-events", "none");
    $("#mobileviewjtservice .container-fluid:last .ServicesPOListIds").attr('readonly', true);
    //$('#tblServices tr:last .ddllistService').select2('enable', false);
    //$('#tblServices tr:last .ddllistService').css('pointer-events', 'none');

    //if (servicePoList.length <= 0 && $("#tblServices tr:last .ServicesPOListIds").val() == undefined) {
    //    GetPOListService();
    //}

    SetServicePoBlankItemToGridMV();
    /*$("#divLoading").hide();*/
});

function SetEquipmentPoBlankItemToGridMV() {
    var ItemCategories = $("#ItemClassIds").val();
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var _url = '/JobTicket/AddBlankEquipmentList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, itemCategories: ItemCategories, jobTypeId: JobClassTypeId, isMobileUI: true },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
            $('#mobileviewjtequip').append(result);
            //$('#tblEquipments tbody').append(result);

            $('#mobileviewjtequip tr').each(function () {
                var value = $(this).find('#EquipmentsPOListIdsMV').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblEquipments tr:last #EquipmentsPOListIdsMV").find('option[value="' + value + '"]').remove();
            });
            $("#tblEquipments tr:last #EquipmentsPOListIdsMV").val('');
            $("#mobileviewjtequip .container-fluid:last #EquipmentsPOListIdsMV").val('');


        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

function SetMaterialPoBlankItemToGridMV() {
    var ItemCategories = $("#ItemClassId").val();
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var _url = '/JobTicket/AddBlankMaterialList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, itemCategories: ItemCategories, jobTypeId: JobClassTypeId, isMobileUI: true },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewMaterialMV').css('pointer-events', 'unset');
            $('#mobileviewjtmaterial').append(result);
            //$('#tblEquipments tbody').append(result);

            $('#mobileviewjtmaterial tr').each(function () {
                var value = $(this).find('#MaterialPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblMaterial tr:last #MaterialPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblMaterial tr:last #MaterialPOListIds").val('');
            $("#mobileviewjtmaterial .container-fluid:last #MaterialPOListIds").val('');
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

function SetServicePoBlankItemToGridMV() {
    var ItemCategories = $("#ItemClassIds").val();
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var afeNumber = $("#AFENumberString").val();
    var index = $('select.form-control.ServicesPOListIds.po-dropdown.select2-services').last().data('index');
    index = index+1;

    var _url = '/JobTicket/AddBlankServiceList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, itemCategories: ItemCategories, jobTypeId: JobClassTypeId, afeNumber: afeNumber, index: index, isMobileUI: true },
        type: 'POST',
        beforeSend: function () {
            showLoader();
        },
        success: function (result) {
            $('#btnAddNewServiceMV').css('pointer-events', 'unset');
            $('#mobileviewjtservice').append(result);

            // Always rebind all services select2 in mobile view
            $('#mobileviewjtservice .select2-services').select2({
                width: '100%',
                placeholder: "-- Select --",
                allowClear: true,
                dropdownParent: $('body'),
                templateResult: formatServiceDropdown,
                templateSelection: formatServiceSelection,
                escapeMarkup: function (markup) { return markup; }
            });

            $(".item-class-dropdown").select2();
            $(".listEquipCharges").select2();
            initializeServiceSelect2('.container-fluid');
        },
        error: function (jqXHR) { },
        complete: function (jqXHR, status) {
            var selectedArr = [];
            $('.ServicesPOListIds').each(function () {
                var selectedval = $(this).val();
                if (selectedval) {
                    selectedArr.push(selectedval);
                }
            });
            $('.ServicesPOListIds').each(function () {
                const $select = $(this);
                $select.find('option').each(function () {
                    const optionVal = $(this).attr('value');
                    if (optionVal && selectedArr.includes(optionVal) && !$select.val()?.includes(optionVal)) {
                        $(this).remove();
                    }
                });
            });
            hideLoader();
        }
    });
}

function SetFleetPoBlankItemToGridMV() {
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    if (branId == undefined || branId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    var ItemCategories = $("#ItemClassIds").val();
    if (ItemCategories == undefined || ItemCategories == "") {
        toastr.info("Please select Item Class", "Validation");
        return;
    }
    var _url = '/JobTicket/AddBlankFleetList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { custId: cusId, branchId: branId, projectId: ProjectId, itemCategories: ItemCategories, jobTypeId: JobClassTypeId, isMobileUI: true },
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
            //$('#tblFleet tbody').append(result);
            $('#mobileviewjtfleet').append(result);

            /*$("#tblFleet tr:last #FleetPOListIds").empty();*/
            // $("#tblFleet tr:last #FleetPOListIds").append("<option value='' selected>-- Select --</option>");
            //$.each(fleetPoList, function (key, value) {
            //    $("#tblFleet tr:last #FleetPOListIds").append("<option data-isasset=" + value.IsAsset + " value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            $('#mobileviewjtfleet tr').each(function () {
                var value = $(this).find('#EquipmentsPOListIdsMV').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblEquipments tr:last #EquipmentsPOListIdsMV").find('option[value="' + value + '"]').remove();
            });
            $("#tblFleet tr:last #FleetPOListIds").val('');
            $("#mobileviewjtfleet .container-fluid:last #FleetPOListIds").val('');

            //$("#tblFleet tr:last .listFleetCharges").empty();
            //$("#tblFleet tr:last .listFleetCharges").append("<option value='' selected>-- Select --</option>");
            //$.each(customerFleetUOMList, function (key, value) {
            //    $("#tblFleet tr:last .listFleetCharges").append("<option value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            /*$("#tblFleet tr:last .listFleetCharges").val('');*/

            /*$(".listFleetCharges").select2();*/
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

function GetEquipmentPOItemDataMV(that) {
     
    $(that).closest("div.table-column").find('.listEquipCharges').empty();
    $(that).closest("div.table-column").find('.listEquipCharges').append("<option value>-- Select --</option>");
    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var isAsset = false;
    if ($(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'true' || $(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }
    var EquipmentId = $(that).val().split(',')[1];
    var cusId = $("#CustomerId").val();
    var subCusId = $("#SubCustomerId").val();
    if (subCusId != undefined && subCusId > 0)
        cusId = subCusId;

    if (EquipmentId == '') {
        $(that).closest("div.table-column").find('.IsMarkUp').attr('checked', false);
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find('.IsTaxApply').attr('checked', false);
    }

    var _url = '/JobTicket/GetEquipmentPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { equipmentId: EquipmentId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POEquipmentUOMId = '';
                POEquipmentUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                POEquipmentUOMId = '';
                POEquipmentUOMName = '';
                $(that).closest("div.table-column").find('.qty').val(0);
                $(that).closest("div.table-column").find('.employeeRate').val(0.00);
                $(that).closest("div.table-column").find('#hdnMarkup').val('');
            }
            else {
                clearTRValueMV(that);

                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest("div.table-column").find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }
                $(that).closest("div.table-column").find('.qty').val(result.Data.Quantity);
                POEquipmentUOMId = result.Data.UOMforCustomerAndVendorId;
                POEquipmentUOMName = result.Data.UOMforCustomerAndVendorName;
                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest("div.table-column").find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest("div.table-column").find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POEquipmentUOMId + "'>" + POEquipmentUOMName + "</option>");
                            $(that).closest("div.table-column").find('.listEquipCharges').val(POEquipmentUOMId);
                            $(that).closest("div.table-column").find('.UOMforCustomerAndVendorId').val(POEquipmentUOMId);
                            $(that).closest("div.table-column").find('.listEquipCharges').select2('enable', true);
                        }
                    }
                }

                $(that).closest("div.table-column").find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest("div.table-column").find('.MarkUpAmount').val(result.Data.Rate);

                //remove bind po item in list.
                //equipmentPoList = equipmentPoList.filter(function (elem) {
                //    return elem.value != POId + ',' + EquipmentId.toUpperCase();
                //});

                $(that).closest("div.table-column").find('#hdnEquipmentId').val(EquipmentId);
                $(that).closest("div.table-column").find('#hdnPOId').val(POId);

                $(that).closest("div.table-column").find('.itemId').val(EquipmentId);
                $(that).closest("div.table-column").find('.PoId').val(POId);
                $(that).closest("div.table-column").find('.IsAsset').val(isAsset);
            }
            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxableMV(that, JobClassType);

            ItemTotalEqupmentMV(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

var POMaterialUOMId;
var POMaterialUOMName;
function GetMaterialPOItemDataMV(that) {
    $(that).closest("div.table-column").find('.listEquipCharges').empty();
    $(that).closest("div.table-column").find('.listEquipCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];

    var isAsset = false;
    if ($(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'true' || $(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }
    var MaterialId = $(that).val().split(',')[1];

    var cusId = $("#CustomerId").val();

    var _url = '/JobTicket/GetMaterialPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { materialId: MaterialId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POMaterialUOMId = '';
                POMaterialUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                $(that).closest("div.table-column").find('.qty').val(0);
                $(that).closest("div.table-column").find('.employeeRate').val(0.00);
                $(that).closest("div.table-column").find('#hdnMarkup').val('');

            }
            else {
                clearTRValueMV(that);

                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest("div.table-column").find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }

                $(that).closest("div.table-column").find('.qty').val(result.Data.Quantity);
                POMaterialUOMId = result.Data.UOMforCustomerAndVendorId;
                POMaterialUOMName = result.Data.UOMforCustomerAndVendorName;
                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest("div.table-column").find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest("div.table-column").find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POMaterialUOMId + "'>" + POMaterialUOMName + "</option>");
                            $(that).closest("div.table-column").find('.listEquipCharges').val(POMaterialUOMId);
                            $(that).closest("div.table-column").find('.UOMforCustomerAndVendorId').val(POMaterialUOMId);
                            $(that).closest("div.table-column").find('.listEquipCharges').select2('enable', true);
                        }
                    }
                }

                $(that).closest("div.table-column").find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest("div.table-column").find('.MarkUpAmount').val(result.Data.Rate);

                //remove bind po item in list.
                materialPoList = materialPoList.filter(function (elem) {
                    return elem.value != POId + ',' + MaterialId.toUpperCase();
                });

                $(that).closest("div.table-column").find('#hdnMaterialId').val(MaterialId);
                $(that).closest("div.table-column").find('#hdnPOId').val(POId);

                $(that).closest("div.table-column").find('.itemId').val(MaterialId);
                $(that).closest("div.table-column").find('.PoId').val(POId);
                $(that).closest("div.table-column").find('.IsAsset').val(isAsset);
            }
            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxableMV(that, JobClassType);

            ItemTotalEqupmentMV(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

var POFleetUOMId;
var POFleetUOMName;
function GetFleetPOItemDataMV(that) {
    $(that).closest("div.table-column").find('.listFleetCharges').empty();
    $(that).closest("div.table-column").find('.listFleetCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var isAsset = false;
    if ($(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'true' || $(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }


    var FleetId = $(that).val().split(',')[1];
    var cusId = $("#CustomerId").val();
    var subCusId = $("#SubCustomerId").val();
    if (subCusId != undefined && subCusId > 0)
        cusId = subCusId;

    var _url = '/JobTicket/GetFleetPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { equipmentId: FleetId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POFleetUOMId = '';
                POFleetUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                POFleetUOMId = '';
                POFleetUOMName = '';
                $(that).closest("div.table-column").find('.fleetHours').val(0);
                $(that).closest("div.table-column").find('.fleetRate').val(0.00);
                $(that).closest("div.table-column").find('#hdnMarkup').val('');
            }
            else {
                if (result.Data.ListOfRateType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfRateType.length; i++) {
                        $(that).closest("div.table-column").find('.listFleetCharges').append("<option value='" + result.Data.ListOfRateType[i].Value + "'>" + result.Data.ListOfRateType[i].Text + "</option>");
                    }
                }

                $(that).closest("div.table-column").find('.fleetHours').val(result.Data.Hours);
                POFleetUOMId = result.Data.UOMforCustomerAndVendorId;
                POFleetUOMName = result.Data.UOMforCustomerAndVendorName;
                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest("div.table-column").find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest("div.table-column").find('.fleetRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest("div.table-column").find('.listFleetCharges').append("<option data-IsPoUOM='true' value='" + POFleetUOMId + "'>" + POFleetUOMName + "</option>");
                            $(that).closest("div.table-column").find('.listFleetCharges').val(POFleetUOMId);
                            $(that).closest("div.table-column").find('.UOMforCustomerAndVendorId').val(POFleetUOMId);
                            $(that).closest("div.table-column").find('.listFleetCharges').select2('enable', true);
                        }
                    }
                }
                $(that).closest("div.table-column").find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest("div.table-column").find('.MarkUpAmount').val(result.Data.Rate);

                //remove bind po item in list.
                fleetPoList = fleetPoList.filter(function (elem) {
                    return elem.value != POId + ',' + FleetId.toUpperCase();
                });

                $(that).closest("div.table-column").find('#hdnFleetId').val(FleetId);
                $(that).closest("div.table-column").find('#hdnPOId').val(POId);
                $(that).closest("div.table-column").find('.itemId').val(FleetId);
                $(that).closest("div.table-column").find('.PoId').val(POId);
                $(that).closest("div.table-column").find('.IsAsset').val(isAsset);
            }

            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxableMV(that, JobClassType);

            ItemTotalMV(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SetHaulPoBlankItemToGridMV() {
    var ItemCategories = $("#ItemClassId").val();
    var JobClassTypeId = $("#JobClassTypeId").val()
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var _url = '/JobTicket/AddBlankHaulList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, itemCategories: ItemCategories, jobTypeId: JobClassTypeId, isMobileUI: true },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewHaulMV').css('pointer-events', 'unset');
            //$('#tblHaul tbody').append(result);

            $('#mobileviewjthaul').append(result);

            $('#tblHaul tbody tr').each(function () {
                var value = $(this).find('#HaulPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblHaul tr:last #HaulPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblHaul tr:last #HaulPOListIds").val('');
            $("#tblHaul tr:last #HaulPOListIds").val('');
            $("#mobileviewjthaul .container-fluid:last #HaulPOListIds").val('');
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

var POServiceUOMId;
var POServiceUOMName;
function GetServicePOItemDataMV(that) {

    $(that).closest('.container-fluid').find('.listEquipCharges').empty();
    $(that).closest('.container-fluid').find('.listEquipCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();
    var ItemCategories = $("#ItemClassIds").val();
    var afeNumber = $("#AFENumber").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var ServicesId = $(that).val().split(',')[1];

    var isAsset = false;
    if ($(that).closest('.container-fluid').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('.container-fluid').find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }

    var cusId = $("#CustomerId").val();
    var subCusId = $("#SubCustomerId").val();
    var jobticketId = $("#JobTicketId").val();

    var _url = '/JobTicket/GetServicePOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: {
            jobticketId: jobticketId,
            itemCategories: ItemCategories,
            serviceId: ServicesId,
            purchaseId: POId,
            projectId: ProjectId,
            custId: cusId,
            subCustomerId: subCusId,
            isAsset: isAsset,
            IsCheckInProject: IsCheckInProject,
            afeNumber: afeNumber
        },
        success: function (result) {
            if (result == "") {
                $('#divLoading').hide();
                toastr.info("No data found.", "Info");
                return;
            }

            if (result.Data == undefined) {
                $(that).closest('.container-fluid').find('.qty').val(0);
                $(that).closest('.container-fluid').find('.employeeRate').val(0.00);
                $(that).closest('.container-fluid').find('.ttlItem').val(0.00);
                $(that).closest('.container-fluid').find('#hdnMarkup').val('');
                $('#divLoading').hide();
            } else {
                clearTRValue(that);
                $row = $(that).closest('.container-fluid');
                $row.find('.listEquipCharges').prop('disabled', false)
                // Populate UOM dropdown
                $(that).closest('.container-fluid').find('.listEquipCharges').empty();
                $(that).closest('.container-fluid').find('.listEquipCharges').append("<option value>-- Select --</option>");
                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest('.container-fluid').find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }
                if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                    if ($row.find(".listEquipCharges option[value='" + result.Data.UOMforCustomerAndVendorId + "']").length === 0) {
                        $row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + result.Data.UOMforCustomerAndVendorId + "'>" + result.Data.UOMforCustomerAndVendorName + "</option>");
                    }
                    $row.find('.listEquipCharges').val(POServiceUOMId);
                    $row.find('.UOMforCustomerAndVendorId').val(POServiceUOMId);
                    $row.find('.listEquipCharges').prop('disabled', false).trigger('change');
                }
                // Set selected UOM value
                $(that).closest('.container-fluid').find('.qty').val(result.Data.Quantity);
                var $qtyWrapper = $(that).closest('.container-fluid').find('.qty-wrapper');
                var max = result.Data.RequiredItemCount;

                // Set attribute
                $qtyWrapper.attr('data-max', max);

                // Remove existing label if present
                $qtyWrapper.find('.required-count-label').remove();

                // Append new label
                $qtyWrapper.append(
                    `<span class="required-count-label" style="position: absolute; top: 50%; right: 0.75rem; transform: translateY(-50%); font-size: 0.85em; color: #888;">/${max}</span>`
                );
                var selectedUOMId = result.Data.UOMforCustomerAndVendorId;
                var selectedUOMName = result.Data.UOMforCustomerAndVendorName;

                // Set the UOM in the dropdown
                $(that).closest('.container-fluid').find('.listEquipCharges').val(selectedUOMId);

                // Update hidden fields for UOM
                $(that).closest('.container-fluid').find('.UOMforCustomerAndVendorId').val(selectedUOMId);
                $(that).closest('.container-fluid').find('.UOMforCustomerAndVendorName').val(selectedUOMName);

                // Reinitialize select2 and trigger change
                $(that).closest('.container-fluid').find('.listEquipCharges').select2('enable', true);
            }

            $(that).closest('.container-fluid').find('#hdnMarkup').val(result.Data.Rate);
            $(that).closest('.container-fluid').find('.employeeRate').val(result.Data.Rate);

            // Remove the PO item from the list
            servicePoList = servicePoList.filter(function (elem) {
                return elem.value != POId + ',' + ServicesId.toUpperCase();
            });

            $(that).closest('.container-fluid').find('#hdnServicesId').val(ServicesId);
            $(that).closest('.container-fluid').find('#hdnPOId').val(POId);

            $(that).closest('.container-fluid').find('.itemId').val(ServicesId);
            $(that).closest('.container-fluid').find('.PoId').val(POId);
            $(that).closest('.container-fluid').find('.IsAsset').val(isAsset);

            // Calculate Job Class Taxable
            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxableServiceMV(that, JobClassType);
            ItemTotalServiceMV(that);
        },
        error: function (jqXHR) {
            console.error("Error in GetServicePOItemDataMV:", jqXHR);
        },
        complete: function (jqXHR, status) {
            var selectedArr = [];
            $('.ServicesPOListIds').each(function () {
                var selectedval = $(this).val();
                if (selectedval) {
                    selectedArr.push(selectedval);
                }
            });
            $('.ServicesPOListIds').each(function () {
                const $select = $(this);
                $select.find('option').each(function () {
                    const optionVal = $(this).attr('value');
                    if (optionVal && selectedArr.includes(optionVal) && !$select.val()?.includes(optionVal)) {
                        $(this).remove();
                    }
                });
            });
        }
    });
}


var POHaulUOMId;
var POHaulUOMName;
function GetHaulPOItemDataMV(that) {
    $(that).closest("div.table-column").find('.listEquipCharges').empty();
    $(that).closest("div.table-column").find('.listEquipCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var isAsset = false;
    if ($(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'true' || $(that).closest("div.table-column").find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }

    var HaulId = $(that).val().split(',')[1];

    var cusId = $("#CustomerId").val();

    var _url = '/JobTicket/GetHaulPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { haulId: HaulId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POHaulUOMId = '';
                POHaulUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                POHaulUOMId = '';
                POHaulUOMName = '';
                $(that).closest("div.table-column").find('.qty').val(0);
                $(that).closest("div.table-column").find('.employeeRate').val(0, 00);
                $(that).closest("div.table-column").find('#hdnMarkup').val('');
            }
            else {
                clearTRValueMV(that);

                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest("div.table-column").find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }

                $(that).closest("div.table-column").find('.qty').val(result.Data.Quantity);
                POHaulUOMId = result.Data.UOMforCustomerAndVendorId;
                POHaulUOMName = result.Data.UOMforCustomerAndVendorName;

                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest("div.table-column").find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest("div.table-column").find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POHaulUOMId + "'>" + POHaulUOMName + "</option>");
                            $(that).closest("div.table-column").find('.listEquipCharges').val(POHaulUOMId);
                            $(that).closest("div.table-column").find('.UOMforCustomerAndVendorId').val(POHaulUOMId);
                            $(that).closest("div.table-column").find('.listEquipCharges').select2('enable', true);
                        }
                    }
                }

                $(that).closest("div.table-column").find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest("div.table-column").find('.MarkUpAmount').val(result.Data.Rate);


                //remove bind po item in list.
                haulPoList = haulPoList.filter(function (elem) {
                    return elem.value != POId + ',' + HaulId.toUpperCase();
                });

                $(that).closest("div.table-column").find('#hdnHaulId').val(HaulId);
                $(that).closest("div.table-column").find('#hdnPOId').val(POId);

                $(that).closest("div.table-column").find('.itemId').val(HaulId);
                $(that).closest("div.table-column").find('.PoId').val(POId);
                $(that).closest("div.table-column").find('.IsAsset').val(isAsset);
            }

            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxableMV(that, JobClassType);

            ItemTotalEqupmentMV(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function clearTRValueMV(that) {
    $(that).closest("div.table-column").find('.listEquipCharges').removeAttr("disabled", "disabled");
    $(that).closest("div.table-column").find('.IsMarkUp').removeAttr("disabled", "disabled");
    $(that).closest("div.table-column").find('.IsMarkUp').attr('checked', false);
    $(that).closest("div.table-column").find('#hdnMarkup').val('');
}

function JobClassTaxableMV(that, JobClassType) {
    if (JobClassType.toLowerCase() == "no") {
        $(that).closest("div.table-column").parent().parent().find('.IsTaxApply').attr("disabled", "disabled");
        $(that).closest("div.table-column").parent().parent().find('.IsTaxApply').attr("checked", false);
        $(that).closest("div.table-column").parent().parent().find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").parent().parent().find(".txtTaxAmount").val(0);
    }
}

function ItemTotalEqupmentMV(that) {
    // IsTax Apply Calculation
    if ($(that).closest("div.table-column").parent().find(".IsTaxApply").is(":checked")) {

        var Hours = $(that).closest("div.table-column").parent().find(".qty").val();
        var Rate = $(that).closest("div.table-column").parent().find(".employeeRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest("div.table-column").parent().find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest("div.table-column").parent().find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest("div.table-column").parent().find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest("div.table-column").parent().find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest("div.table-column").parent().find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest("div.table-column").parent().find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest("div.table-column").parent().find(".employeeRate").val()) * parseFloat($(that).closest("div.table-column").parent().find(".qty").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest("div.table-column").parent().find(".employeeRate").val()) * parseFloat($(that).closest("div.table-column").parent().find(".qty").val());
    }
    $(that).closest("div.table-column").parent().find(".ttlItem").val(ttl.toFixed(2))
}

function EquipIsMarkUpMV(that, type) {
    var id;
    var name;
    if (type == "Equpment") {
        if (POEquipmentUOMId == undefined || POEquipmentUOMId == '') {
            POEquipmentUOMId = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorId').val();
            POEquipmentUOMName = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorName').val();
            id = POEquipmentUOMId;
            name = POEquipmentUOMName;
        }
        else {
            id = POEquipmentUOMId;
            name = POEquipmentUOMName;
        }
    }
    else if (type == "Haul") {
        if (POHaulUOMId == undefined || POHaulUOMId == '') {
            POHaulUOMId = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorId').val();
            POHaulUOMName = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorName').val();
            id = POHaulUOMId;
            name = POHaulUOMName;
        }
        else {
            id = POHaulUOMId;
            name = POHaulUOMName;
        }
    }
    else if (type == "Service") {
        if (POServiceUOMId == undefined || POServiceUOMId == '') {
            POServiceUOMId = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorId').val();
            POServiceUOMName = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorName').val();
            id = POServiceUOMId;
            name = POServiceUOMName;
        }
        else {
            id = POServiceUOMId;
            name = POServiceUOMName;
        }
    }
    else if (type == "Material") {
        if (POMaterialUOMId == undefined || POMaterialUOMId == '') {
            POMaterialUOMId = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorId').val();
            POMaterialUOMName = $(that).closest("div.table-column").parent().find('.POUOMforCustomerAndVendorName').val();
            id = POMaterialUOMId;
            name = POMaterialUOMName;
        }
        else {
            id = POMaterialUOMId;
            name = POMaterialUOMName;
        }
    }
    $(that).closest("div.table-column").parent().find('.listEquipCharges').select2();
    $(that).closest("div.table-column").parent().find('.listEquipCharges').select2('enable');
    $(that).closest("div.table-column").parent().find(".listEquipCharges option[data-IsPoUOM='true']").remove();
    $(that).closest("div.table-column").parent().find('.listEquipCharges').val('');
    $(that).closest("div.table-column").parent().find(".listEquipCharges").trigger("change");
    if (that.checked) {
        $(that).closest("div.table-column").parent().find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + id + "'>" + name + "</option>");
        $(that).closest("div.table-column").parent().find('.listEquipCharges').val(id);
        $(that).closest("div.table-column").parent().find('.UOMforCustomerAndVendorId').val(id);
        $(that).closest("div.table-column").parent().find('.listEquipCharges').select2('enable', true);
        $(that).closest("div.table-column").parent().find('.IsMarkUp').val(true);
        var rate = $(that).closest("div.table-column").find('#hdnMarkup').val();
        if (rate != null || rate != "" || rate != undefined)
            $(that).closest("div.table-column").parent().find('.employeeRate').val(parseFloat(rate).toFixed(2));
        else
            $(that).closest("div.table-column").parent().find('.employeeRate').val(0.00);

        CalculationTaxesPOSMV(that, false, 0);
    } else {
        $(that).closest("div.table-column").parent().find('.IsMarkUp').val(false);
        $(that).closest("div.table-column").parent().find('.employeeRate').val(0.00);
    }

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxableMV(that, JobClassType);

    ItemTotalEqupmentMV(that);
}

function FeetIsMarkUpMV(that) {
    if (POFleetUOMId == undefined || POFleetUOMId == '') {

        POFleetUOMId = $(that).closest("div.table-column").find('.POUOMforCustomerAndVendorId').val();
        POFleetUOMName = $(that).closest("div.table-column").find('.POUOMforCustomerAndVendorName').val();
    }
    $(that).closest("div.table-column").find('.listFleetCharges').select2();
    $(that).closest("div.table-column").find('.listFleetCharges').select2('enable');
    $(that).closest("div.table-column").find(".listFleetCharges option[data-IsPoUOM='true']").remove();
    $(that).closest("div.table-column").find('.listFleetCharges').val('');
    $(that).closest("div.table-column").find(".listFleetCharges").trigger("change");
    if (that.checked) {
        $(that).closest("div.table-column").find('.listFleetCharges').append("<option data-IsPoUOM='true' value='" + POFleetUOMId + "'>" + POFleetUOMName + "</option>");
        $(that).closest("div.table-column").find('.listFleetCharges').val(POFleetUOMId);
        $(that).closest("div.table-column").find('.UOMforCustomerAndVendorId').val(POFleetUOMId);
        $(that).closest("div.table-column").find('.listFleetCharges').select2('enable', true);
        $(that).closest("div.table-column").find('.IsMarkUp').val(true);
        var rate = $(that).closest("div.table-column").find('#hdnMarkup').val();
        if (rate != null || rate != "" || rate != undefined)
            $(that).closest("div.table-column").find('.fleetRate').val(parseFloat(rate).toFixed(2));
        else
            $(that).closest("div.table-column").find('.fleetRate').val(0.00);

        CalculationTaxForFleetMV(that);
    } else {
        $(that).closest("div.table-column").find('.IsMarkUp').val(false);
        $(that).closest("div.table-column").find('.fleetRate').val(0.00);
    }

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxableMV(that, JobClassType);

    ItemTotalMV(that);
}

function SetMaterialRatesMV(that) {
    if ($(that).closest("div.table-column").find('.IsMarkUp').is(":checked") || $(that).closest("div.table-column").find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest("div.table-column").find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest("div.table-column").find("#MaterialPOListIds") != undefined && $(that).closest("div.table-column").find(".itemId") == '') {
        itemId = $(that).closest("div.table-column").find("#MaterialPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest("div.table-column").find("#MaterialPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest("div.table-column").find(".itemId").val();
        purchaseOrderId = $(that).closest("div.table-column").find(".PoId").val();
    }
    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".IsTaxApply").attr('checked', false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }

    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetMaterialItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest("div.table-column").find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest("div.table-column").find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest("div.table-column").find('.employeeRate').val(0.00);
                $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
            }
            JobClassTaxableMV(that, JobClassType);
            ItemTotalEqupmentMV(that);
        },
        error: function (e) {
        }
    });
}

function SetEquipmentRateMV(that) {
    if ($(that).closest("div.table-column").find('.IsMarkUp').is(":checked") || $(that).closest("div.table-column").find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest("div.table-column").find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest("div.table-column").find(".ServicesPOListIds") != undefined && $(that).closest("div.table-column").find(".ServicesPOListIds") == '') {
        itemId = $(that).closest("div.table-column").find(".ServicesPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest("div.table-column").find(".ServicesPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest("div.table-column").find(".itemId").val();
        purchaseOrderId = $(that).closest("div.table-column").find(".PoId").val();
    }

    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".IsTaxApply").attr('checked', false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var subCusId = $("#SubCustomerId").val();
    if (subCusId != undefined && subCusId > 0)
        supId = subCusId;
    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetServiceItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest("div.table-column").find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest("div.table-column").find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest("div.table-column").find('.employeeRate').val(0.00);
                $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
            }
            JobClassTaxableMV(that, JobClassType);
            ItemTotalEqupmentMV(that);
        },
        error: function (e) {
        }
    });
}


function SetHaulRateMV(that) {
    if ($(that).closest("div.table-column").find('.IsMarkUp').is(":checked") || $(that).closest("div.table-column").find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest("div.table-column").find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var itemId;
    var purchaseOrderId;
    if ($(that).closest("div.table-column").find("#HaulPOListIds") != undefined && $(that).closest("div.table-column").find("#HaulPOListIds") == '') {
        itemId = $(that).closest("div.table-column").find("#HaulPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest("div.table-column").find("#HaulPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest("div.table-column").find(".itemId").val();
        purchaseOrderId = $(that).closest("div.table-column").find(".PoId").val();
    }
    var supId = $("#CustomerId").val();
    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".IsTaxApply").attr('checked', false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var subCusId = $("#SubCustomerId").val();
    if (subCusId != undefined && subCusId > 0)
        cusId = subCusId;
    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetHaulItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest("div.table-column").find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest("div.table-column").find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest("div.table-column").find('.employeeRate').val(0.00);
                $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
            }
            JobClassTaxableMV(that, JobClassType);
            ItemTotalEqupmentMV(that);
        },
        error: function (e) {
        }
    });
}

function SetServiceRateMV(that) {
    if ($(that).closest("div.table-column").find('.IsMarkUp').is(":checked") || $(that).closest("div.table-column").find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest("div.table-column").find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest("div.table-column").find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest("div.table-column").find(".ServicesPOListIds") != undefined && $(that).closest("div.table-column").find(".ServicesPOListIds") == '') {
        itemId = $(that).closest("div.table-column").find(".ServicesPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest("div.table-column").find(".ServicesPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest("div.table-column").find(".itemId").val();
        purchaseOrderId = $(that).closest("div.table-column").find(".PoId").val();
    }

    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest("div.table-column").find('.employeeRate').val(0.00);
        $(that).closest("div.table-column").find(".IsTaxApply").attr('checked', false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var subCusId = $("#SubCustomerId").val();
    if (subCusId != undefined && subCusId > 0)
        supId = subCusId;
    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetServiceItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("div.table-column").find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest("div.table-column").find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest("div.table-column").find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest("div.table-column").find('.employeeRate').val(0.00);
                $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
            }
            JobClassTaxableMV(that, JobClassType);
            ItemTotalEqupmentMV(that);
        },
        error: function (e) {
        }
    });
}

function ItemTotalEmployeeMV(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // IsTax Apply Calculation
    if ($(that).closest("div.table-column").find(".IsTaxApply").is(":checked")) {
        $(that).closest("div.table-column").find(".IsTaxApply").val(true);
        var Hours = $(that).closest("div.table-column").find(".empHours").val();
        var Rate = $(that).closest("div.table-column").find(".employeeRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest("div.table-column").find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest("div.table-column").find(".IsTaxApply").val(false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest("div.table-column").find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest("div.table-column").find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest("div.table-column").find(".employeeRate").val()) * parseFloat($(that).closest("div.table-column").find(".empHours").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest("div.table-column").find(".employeeRate").val()) * parseFloat($(that).closest("div.table-column").find(".empHours").val());
    }
    $(that).closest("div.table-column").find(".ttlItem").val(ttl.toFixed(2))
}
function CalculationTaxMV(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest("div.table-column").find('.UOMType').val() != undefined) {
        if ($(that).closest("div.table-column").find('.UOMType').val().toLowerCase() == 'count') {
            var fqty = Math.trunc($(that).closest("div.table-column").find('.empHours').val());
            $(that).closest("div.table-column").find('.empHours').val(fqty);
        }
    }
    var Hours = $(that).closest("div.table-column").find(".empHours").val();
    var Rate = $(that).closest("div.table-column").find(".employeeRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

    $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest("div.table-column").find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxableMV(that, JobClassType);

    ItemTotalEmployeeMV(that);
}

function SetEmployeeRateMV(that) {
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        /*$(that).closest('tr').find('.listFleetCharges').val(null).select2();*/
        return;
    }
    var selectedText = $(that).closest("div.table-column").find(".listEmpCharges option:selected").text();
    //if (selectedText.toLowerCase().startsWith("daily")) {
    //    //empHours
    //    $(that).closest('tr').find('.empHours').val(1)
    //    CalculationTax(that);
    //    var totalEmpHour = parseFloat($(that).closest('tr').find('.UsedHours').val());
    //    var ActualHours = parseFloat($(that).closest('tr').find('.TotalHours').val());
    //    var usedHours = parseFloat($(that).closest('tr').find('.NoOfHoursDay').val());
    //    var empName = $(that).closest('tr').find(".listEmployee :selected").text();

    //    if ($(that).closest('tr').find('.IsProjectMarkup').val() == 'true') {
    //        if ((totalEmpHour + usedHours) > ActualHours) {
    //            $(that).closest('tr').find(".listEmpCharges").val('');
    //            $(that).closest('tr').find(".listEmpCharges").trigger('change');
    //            $(that).closest('tr').find(".listEmpCharges").focus();
    //            toastr.info(empName + "'s " + ActualHours + " hours kick in. You cannot create an entry with Daily UOM. Please create an entry with Hourly UOM.", "Validation");
    //            return;
    //        }
    //    }
    //}
    if (selectedText != undefined && selectedText.toLowerCase().startsWith('mileage')) {
        var mileageRequestId = $(that).closest("div.table-column").find(".employeeTitle").val();
        if (mileageRequestId == undefined) {
            mileageRequestId = $(that).closest("div.table-column").find(".EmployeeTitleId").val();
        }
        $.ajax({
            url: "/JobTicket/GetMileageRequestData",
            type: "GET",
            data: { mileageRequestId: mileageRequestId },
            dataType: "json",
            traditional: true,
            success: function (response) {
                if (response.Code == 200) {
                    if ($(that).val().toUpperCase() == response.Data.UOMId.toUpperCase())
                        $(that).closest("div.table-column").find(".employeeRate").val(parseFloat(response.Data.BillableRate).toFixed(2));
                    else
                        $(that).closest("div.table-column").find(".employeeRate").val(0.00);

                    $(that).closest("div.table-column").find(".UOMType").val(response.Data.UOMType);
                }
                else {
                    $(that).closest("div.table-column").find(".employeeRate").val(0.00);
                }
                JobClassTaxableMV(that, JobClassType);
                ItemTotalEmployeeMV(that);
            },
            error: function () {
            }
        });
        return;
    }

    if (selectedText != undefined && selectedText.toLowerCase().startsWith("hourly") || selectedText.toLowerCase().startsWith("daily")) {

        $('.startTime').datetimepicker({
            useCurrent: true,
            format: "hh:mm A",
            //defaultDate: new Date()
        }).on('dp.change', function () {
            StartTimePicMV(this);
        });

        $('.endTime').datetimepicker({
            useCurrent: true,
            format: "hh:mm A",
        }).on('dp.change', function () {
            EndTimePicMV(this);
        });

        $(that).closest("div.table-column").find('.startTime').css("display", "block")
        $(that).closest("div.table-column").find('.endTime').css("display", "block")

    }
    else {
        $(that).closest("div.table-column").find('.startTime').css("display", "none");
        $(that).closest("div.table-column").find('.endTime').css("display", "none");
    }
    if ($(that).closest("div.table-column").find('.IsPrediem').val() == 'true' || $(that).closest("div.table-column").find('.IsPrediem').val() == 'True') {
        var perDiemRequestId = $(that).closest("div.table-column").find(".employeeTitle").val();
        if (perDiemRequestId == undefined) {
            perDiemRequestId = $(that).closest("div.table-column").find(".EmployeeTitleId").val();
        }
        var employeeId = $(that).closest("div.table-column").find(".listEmployee ").val();
        if (employeeId == undefined) {
            employeeId = $(that).closest("div.table-column").find(".employeeId").val();
        }

        $.ajax({
            url: "/JobTicket/GetPerDiemRequestData",
            type: "GET",
            data: { perDiemRequestId: perDiemRequestId, employeeId: employeeId },
            dataType: "json",
            traditional: true,
            success: function (response) {
                if (response.Code == 200) {
                    if ($(that).val().toUpperCase() == response.Data.UOMId.toUpperCase())
                        $(that).closest("div.table-column").find(".employeeRate").val(parseFloat(response.Data.PerDiemRate).toFixed(2));
                    else
                        $(that).closest("div.table-column").find(".employeeRate").val(0.00);

                    $(that).closest("div.table-column").find(".UOMType").val(response.Data.UOMType);
                }
                else {
                    $(that).closest("div.table-column").find(".employeeRate").val(0.00);
                }
                JobClassTaxableMV(that, JobClassType);
                ItemTotalEmployeeMV(that);
            },
            error: function () {
            }
        });
        return;
    }

    var EmpId = $(that).closest("div.table-column").find(".employeeTitle").val();
    if (EmpId == undefined) {
        EmpId = $(that).closest("div.table-column").find(".EmployeeTitleId").val();
    }
    var rateId = $(that).closest("div.table-column").find(".listEmpCharges").val();
    var supId = $("#CustomerId").val();
    var Quantity = $(that).closest("div.table-column").find(".empHours").val();
    var IsProjectMarkup = $(that).closest("div.table-column").find(".IsProjectMarkup").val();
    var JobClassTypeId = $("#JobClassTypeId").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var BranchLocationId = $("#BranchLocationId").val();
    var employeeId = $(that).closest("div.table-column").find(".listEmployee ").val();
    if (employeeId == undefined) {
        employeeId = $(that).closest("div.table-column").find(".employeeId").val();
    }
    //var EmpId = $(that).val();
    if (supId == "" || EmpId == "") {
        $(that).closest("div.table-column").find(".IsTaxApply").prop('checked', false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".employeeRate").val(0.00);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var SubCustomerId = $("#SubCustomerId").val();

    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, subCustomerId: SubCustomerId, employeeId: EmpId, rateId: rateId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, UserId: employeeId, IsProjectMarkup: IsProjectMarkup },
        url: '/JobTicket/GetEmployeeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("div.table-column").find(".employeeRate").val(parseFloat(res.data.Rate).toFixed(2));

                $(that).closest("div.table-column").find(".IsTaxApply").prop('checked', res.data.IsTaxApply);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest("div.table-column").find(".UOMType").val(res.data.UOMType);
                //Call Function For Get Tax and calculation.
                // GetTax(that);
            }
            else {
                $(that).closest("div.table-column").find(".IsTaxApply").prop('checked', false);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
                $(that).closest("div.table-column").find(".employeeRate").val(0.00);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
                /*toastr.info(res.Message, "Validation")*/
            }
            JobClassTaxableMV(that, JobClassType);
            ItemTotalEmployeeMV(that);
        },
        error: function (e) {
            $(that).closest("div.table-column").find(".IsTaxApply").prop('checked', false);
            $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
            $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
            $(that).closest("div.table-column").find(".employeeRate").val(0.00);
        }
    });
    //var rateTypeId = $(that).val();
    //if (EmployeeRate != null) {
    //    switch (rateTypeId) {
    //        case "1":
    //            $(that).closest('tr').find('.employeeRate').val(EmployeeRate.data.Rate);
    //            break;
    //        case "2":
    //            $(that).closest('tr').find('.employeeRate').val(EmployeeRate.data.OvertimeRate);
    //            break;
    //        case "3":
    //            $(that).closest('tr').find('.employeeRate').val(0);
    //            break;
    //        default:
    //            $(that).closest('tr').find('.employeeRate').val(0);
    //    }
    //}
}

function StartTimePicMV(that) {
    calculateTimeDifferenceMV(that);
}

function EndTimePicMV(that) {
    calculateTimeDifferenceMV(that);
}

function calculateTimeDifferenceMV(that) {
    var selectedText = $(that).closest("div.table-column").find(".listEmpCharges option:selected").text();
    if (selectedText != undefined && selectedText.toLowerCase().startsWith("daily")) {
        $(that).closest("div.table-column").find('.empHours').val(1);
        CalculationTaxMV(that);
        return;
    }
    var start = $(that).closest("div.table-column").find('.startTime').val();
    var end = $(that).closest("div.table-column").find('.endTime').val();

    if (start && end) {
        // Convert both times to 24-hour format
        var startTime = convertTime12to24MV(start);
        var endTime = convertTime12to24MV(end);

        // Parse times
        var startParts = startTime.split(':');
        var endParts = endTime.split(':');
        var startHour = parseInt(startParts[0]);
        var startMinute = parseInt(startParts[1]);
        var endHour = parseInt(endParts[0]);
        var endMinute = parseInt(endParts[1]);

        // If end time is less than start time, it means the end time is on the next day
        if (endHour < startHour || (endHour === startHour && endMinute < startMinute)) {
            endHour += 24; // Add 24 hours to end time
        }

        // Calculate the time difference
        var totalMinutes = (endHour * 60 + endMinute) - (startHour * 60 + startMinute);
        var hours = Math.floor(totalMinutes / 60);
        var minutes = totalMinutes % 60;

        // Convert to decimal
        var timeInDecimal = parseFloat(hours + (minutes / 60)).toFixed(2);
        $(that).closest("div.table-column").find('.empHours').val(timeInDecimal);
        CalculationTaxMV(that);
    }
}

function convertTime12to24MV(time12h, toRemove = 0) {
    const [time, modifier] = time12h.split(' ');
    let [hours, minutes] = time.split(':');

    // Convert 12 AM/PM to 00 for 24-hour format
    if (hours === '12') {
        hours = '00';
    }

    // Convert PM times to 24-hour format
    if (modifier === 'PM') {
        hours = parseInt(hours, 10) + 12;
    }

    // Convert time to total minutes
    let totalMinutes = (parseInt(hours) * 60) + parseInt(minutes);

    if (toRemove != 0) {
        // Split the decimal part of toRemove into hours and minutes
        let decimalHours = parseFloat(toRemove);
        let hoursToRemove = Math.floor(decimalHours);  // Get the integer part (hours)
        let minutesToRemove = Math.round((decimalHours - hoursToRemove) * 60);  // Convert decimal part to minutes

        // Subtract the hours and minutes
        totalMinutes -= (hoursToRemove * 60 + minutesToRemove);

        // Adjust for negative time (if we go past midnight)
        if (totalMinutes < 0) {
            totalMinutes = 1440 + totalMinutes;  // 1440 = 24 * 60 (total minutes in a day)
        }
    }

    // Convert total minutes back to hours and minutes
    hours = Math.floor(totalMinutes / 60);
    minutes = totalMinutes % 60;

    // Format the hours and minutes to always have two digits
    return `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}`;
}
function GetEmployeesByTitleId(employeeTitleId, row, supervisorId, branchId) {
    setTimeout(function () {
        if (!employeeTitleId) {
        alert("Please select Employee Title");
        return;
    }

    if (!supervisorId || supervisorId === "00000000-0000-0000-0000-000000000000") {
        alert("Please select Supervisor");
        return;
    }

    if (!branchId || branchId === "0") {
        alert("Please select Branch Location");
        return;
    }

        $.ajax({
            url: "/JobTicket/GetEmployeesByTitleId",
            type: 'GET',
            data: {
                employeeTitleId: employeeTitleId,
                supervisorId: supervisorId,
                branchId: branchId
            },
            success: function (data) {
                // Find the employee dropdown in the given row
                var dropdown = row.find('.listEmployee');

                // Store the currently selected value before clearing the options
                var currentSelection = dropdown.val();

                // Get the existing options
                var existingOptions = dropdown.find('option').map(function () {
                    return $(this).val();
                }).get();

                // Check if the new options are different from the existing ones
                var isSameOptions = data.length === existingOptions.length && data.every(emp => existingOptions.includes(emp.Value));

                if (!isSameOptions) {
                    // Clear the dropdown and append new options
                    dropdown.empty();
                    dropdown.append('<option value="">-- Select --</option>');

                    // Add new employee options
                    $.each(data, function (index, employee) {
                        dropdown.append('<option value="' + employee.Value + '">' + employee.Text + '</option>');
                    });

                    // If the previous selection is still valid, keep it selected
                    if (currentSelection && dropdown.find('option[value="' + currentSelection + '"]').length > 0) {
                        dropdown.val(currentSelection);
                    }
                }
            },
            error: function (xhr, status, error) {
                alert('Error fetching employees: ' + error);
            }
        });
    }, 200);
}

function GetPrediemDataMV(that) {
    var employeeTitleId = $(that).val();
    var thatt = $(that).closest('.container-fluid');
    var supervisorId = $('#SupervisorId').val();
    var branchId = $('#BranchLocationId').val();


    var empId = $(thatt).closest('.container-fluid').find(".listEmployee").val();
    if (employeeTitleId && (empId == '' || empId == undefined)) {
        GetEmployeesByTitleId(employeeTitleId, thatt, supervisorId, branchId);
    }
    $(that).closest("div.table-column").find(".empHours").val(0);
    $(that).closest("div.table-column").find(".employeeRate").val(0.00);
    $(that).closest("div.table-column").find(".ttlItem").val(0);
    if ($(that).val() == '') {
        $(that).closest("div.table-column").find(".listEmpCharges").val('');
        $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
        return;
    }

    if ($(that).closest("div.table-column").find('.employeeTitle option:selected').attr("data-isprediem") == 'true' || $(that).closest("div.table-column").find('.employeeTitle option:selected').attr("data-isprediem") == 'True') {
        $(that).closest("div.table-column").find(".listEmpCharges").val('');
        $(that).closest("div.table-column").find(".listEmpCharges").removeProp('disabled');
        $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
        $(that).closest("div.table-column").find('.empHours').val(1);
        $(that).closest("div.table-column").find('.IsPrediem').val(true);
        $(that).closest("div.table-column").find('.empHours').css({ "pointer-events": "none" });
        $(that).closest("div.table-column").find('.empHours').attr("readonly", "readonly")

        var employeeId = $(that).closest("div.table-column").find('.listEmployee').val();
        if (employeeId == undefined || employeeId == '') {
            return;
        }
        var perDiemRequestId = $(that).val();
        if (perDiemRequestId == undefined || perDiemRequestId == '') {
            return;
        }

        $.ajax({
            url: "/JobTicket/GetPerDiemRequestData",
            type: "GET",
            data: { perDiemRequestId: perDiemRequestId, employeeId: employeeId },
            dataType: "json",
            traditional: true,
            success: function (response) {
                if (response.Code == 200) {
                    $(that).closest("div.table-column").find('.listEmpCharges').empty();
                    $(that).closest("div.table-column").find('.listEmpCharges').append("<option value>-- Select --</option>");
                    $(that).closest("div.table-column").find('.listEmpCharges').append("<option value='" + response.Data.UOMId + "'>" + response.Data.UOMName + "</option>");
                    $(that).closest("div.table-column").find(".listEmpCharges").val(response.Data.UOMId);
                    $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
                    $(that).closest("div.table-column").find(".employeeRate").val(parseFloat(response.Data.PerDiemRate).toFixed(0));
                    $(that).closest("div.table-column").find(".IsTaxApply").prop('checked', false);
                    var Hours = $(that).closest("div.table-column").find(".empHours").val();
                    var Rate = response.Data.PerDiemRate;
                    var taxApply = 0;
                    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

                    if (ApplicableTax > 0)
                        taxApply = (totalAmount * ApplicableTax) / 100;
                    else
                        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
                    $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
                    $(that).closest("div.table-column").find(".txtTaxAmount").val(taxApply.toFixed(2));
                }
                else {
                }
            },
            error: function () {
            }
        });
    }
    else if ($(that).closest("div.table-column").find('.employeeTitle option:selected').attr("data-ismilagerequest") == 'true' || $(that).closest("div.table-column").find('.employeeTitle option:selected').attr("data-ismilagerequest") == 'True') {
        var mileageRequestId = $(that).val();
        $(that).closest("div.table-column").find(".MileageRequestId").val(mileageRequestId);
        $(that).closest("div.table-column").find(".listEmpCharges").val('');
        $(that).closest("div.table-column").find(".listEmpCharges").removeProp('disabled');
        $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
        $(that).closest("div.table-column").find('.empHours').val(1);
        $(that).closest("div.table-column").find('.empHours').css({ "pointer-events": "unset" });
        $(that).closest("div.table-column").find('.empHours').removeAttr("readonly")

        if (mileageRequestId == undefined || mileageRequestId == '') {
            return;
        }

        $.ajax({
            url: "/JobTicket/GetMileageRequestData",
            type: "GET",
            data: { mileageRequestId: mileageRequestId },
            dataType: "json",
            success: function (response) {
                if (response.Code == 200) {
                    $(that).closest("div.table-column").find('.listEmpCharges').empty();
                    $(that).closest("div.table-column").find('.listEmpCharges').append("<option value>-- Select --</option>");
                    $(that).closest("div.table-column").find('.listEmpCharges').append("<option value='" + response.Data.UOMId + "'>" + response.Data.UOMName + "</option>");
                    $(that).closest("div.table-column").find(".listEmpCharges").val(response.Data.UOMId);
                    $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
                    $(that).closest("div.table-column").find(".employeeRate").val(parseFloat(response.Data.BillableRate).toFixed(2));
                    $(that).closest("div.table-column").find(".IsTaxApply").prop('checked', false);
                    var Hours = $(that).closest("div.table-column").find(".empHours").val();
                    var Rate = response.Data.BillableRate;
                    var taxApply = 0;
                    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

                    if (ApplicableTax > 0)
                        taxApply = (totalAmount * ApplicableTax) / 100;
                    else
                        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
                    $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
                    $(that).closest("div.table-column").find(".txtTaxAmount").val(taxApply.toFixed(2));
                }
                else {
                }
            },
            error: function () {
            }
        });
    }
    else {
        $(that).closest("div.table-column").find(".listEmpCharges").removeProp('disabled');
        $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
        $(that).closest("div.table-column").find('.IsPrediem').val(false);
        $(that).closest("div.table-column").find('.empHours').css({ "pointer-events": "unset" });
        $(that).closest("div.table-column").find('.empHours').removeAttr("readonly")

        var ProjectId = $("#ProjectId").val();
        var cusId = $("#CustomerId").val();
        var employeeTitleId = $(that).val();
        var subCusId = $("#SubCustomerId").val();
        if (subCusId != undefined && subCusId > 0)
            cusId = subCusId;

        var _url = '/JobTicket/GetEmployeeUOM';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { employeeTitleId: employeeTitleId, projectId: ProjectId, custId: cusId },
            success: function (result) {
                if (result.Code == 200) {
                    $(that).closest("div.table-column").find('.IsProjectMarkup').val(result.Data.IsProjectMarkup)

                    $(that).closest("div.table-column").find('.listEmpCharges').empty();
                    $(that).closest("div.table-column").find('.listEmpCharges').append("<option value>-- Select --</option>");

                    if (result.Data.ListOfEmployeeChargesType.length > 0) {
                        for (var i = 0; i < result.Data.ListOfEmployeeChargesType.length; i++) {
                            $(that).closest("div.table-column").find('.listEmpCharges').append("<option value='" + result.Data.ListOfEmployeeChargesType[i].Value + "'>" + result.Data.ListOfEmployeeChargesType[i].Text + "</option>");
                        }
                    }

                }
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    }
}

function GetEmployeePrediemMV(that) {

    $(that).closest("div.table-column").find(".employeeTitle").val('');
    $(that).closest("div.table-column").find(".listEmpCharges").val('');
    $(that).closest("div.table-column").find(".listEmpCharges").trigger("change");
    $(that).closest("div.table-column").find(".empHours").val(0);
    $(that).closest("div.table-column").find(".employeeRate").val(0.00);
    $(that).closest("div.table-column").find(".ttlItem").val(0);

    var employeeId = $(that).val();
    var jobTicketDate = $("#JobDate").val();
    var customerId = $("#CustomerId").val();
    var projectId = $("#ProjectId").val();
    if (employeeId == undefined || employeeId == '') {
        return;
    }
    if (jobTicketDate == undefined || jobTicketDate == '') {
        return;
    }
    if (customerId == undefined || customerId == '') {
        return;
    }

    var _url = '/JobTicket/GetEmployeePrediem';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { employeeId: employeeId, jobTicketDate: jobTicketDate, customerId: customerId, projectId: projectId },
        success: function (response) {
            if (response.Data.IsEmpPayroll == false) {
                toastr.info("Selected employee payoll setting not found.", "Info");
            }
            if (response.Code == 200 && response.Data != undefined) {
                $(that).closest("div.table-column").find(".TotalHours").val(response.Data.TotalHours)
                $(that).closest("div.table-column").find(".UsedHours").val(response.Data.UsedHours)
                $(that).closest("div.table-column").find(".NoOfHoursDay").val(response.Data.NoOfHoursDay)
                $(that).closest("div.table-column").find(".IsProjectMarkup").val(response.Data.IsProjectMarkup)

                $(that).closest("div.table-column").find(".employeeTitle option[data-isprediem='true']").remove();
                if (response.Data.ListOfEmployeePreDiem.length > 0) {
                    for (var i = 0; i < response.Data.ListOfEmployeePreDiem.length; i++) {
                        $(that).closest("div.table-column").find(".employeeTitle").append("<option data-isprediem='true' value='" + response.Data.ListOfEmployeePreDiem[i].Value + "'>" + response.Data.ListOfEmployeePreDiem[i].Text + "</option>");
                    }
                }
                if (response.Data.ListOfMileageRequest.length > 0) {
                    for (var i = 0; i < response.Data.ListOfMileageRequest.length; i++) {
                        $(that).closest("div.table-column").find(".employeeTitle").append("<option data-isMilageRequest='true' value='" + response.Data.ListOfMileageRequest[i].Value + "'>" + response.Data.ListOfMileageRequest[i].Text + "</option>");
                    }
                }
                if (response.Data.EmployeeTitleId != '00000000-0000-0000-0000-000000000000') {
                    $(that).closest("div.table-column").find(".employeeTitle").val(response.Data.EmployeeTitleId.toUpperCase());
                    $(that).closest("div.table-column").find(".employeeTitle").trigger("change");

                }
                else {
                    $(that).closest("div.table-column").find(".employeeTitle").val('');
                }

            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}
function CalculationTaxForFleetMV(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest("div.table-column").find('.UOMType').val() != undefined) {
        if ($(that).closest("div.table-column").find('.UOMType').val().toLowerCase() == 'count') {
            var fqty = Math.trunc($(that).closest("div.table-column").find('.fleetHours').val());
            $(that).closest("div.table-column").find('.fleetHours').val(fqty);
        }
    }

    // Check Enter Value is PO Same or Not
    var Poid = $(that).closest("div.table-column").find(".PoId").val();
    var jobticketDetailId = $(that).closest("div.table-column").find(".jobticketDetailId").val();
    var Hours = $(that).closest("div.table-column").find(".fleetHours").val();
    var ItemId = $(that).closest("div.table-column").find(".itemId").val();

    var IsAsset = $(that).closest("div.table-column").find(".IsAsset").val();
    if (IsAsset.toLowerCase() == "false") {
        var _url = '/JobTicket/MatchPOReceiveQuantity';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { itemId: ItemId, poId: Poid, type: 2, detailId: jobticketDetailId },
            async: false,
            success: function (res) {
                if (res.Code == 200) {
                    //if (parseFloat(Hours) > parseFloat(res.Data.Data)) {
                    //    toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                    //    $(that).closest('tr').find('.fleetHours').val(parseFloat(res.Data.Data));
                    //}
                    var type = 'Fleet';
                    var jtUsedQty = getSumOfQty(Poid, ItemId, type);
                    jtUsedQty = isNaN(jtUsedQty) ? 0 : jtUsedQty;
                    res.Data.TotalQty = parseFloat(res.Data.TotalQty) + parseFloat(jtUsedQty);
                    res.Data.POQty = parseFloat(res.Data.POQty) + parseFloat(jtUsedQty);
                    if (res.Data.RecurringType == 2) {
                        if (parseFloat(Hours) > parseFloat(res.Data.TotalQty)) {
                            toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                            $(that).closest("div.table-column").find('.qty').val(parseFloat(res.Data.TotalQty).toFixed(2));
                            $(that).closest("div.table-column").find('.fleetHours').val(parseFloat(res.Data.TotalQty).toFixed(2));
                        }
                    }
                    else if (parseFloat(Hours) > parseFloat(res.Data.POQty)) {
                        toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                        $(that).closest("div.table-column").find('.qty').val(parseFloat(res.Data.POQty).toFixed(2));
                        $(that).closest("div.table-column").find('.fleetHours').val(parseFloat(res.Data.POQty).toFixed(2));
                    }
                } else {
                    $(that).closest("div.table-column").find('.fleetHours').val(0);
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data");*/
            }
        });
    }

    var Rate = $(that).closest("div.table-column").find(".fleetRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

    $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest("div.table-column").find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxableMV(that, JobClassType);

    ItemTotalMV(that);
}
function SetFleetRateMV(that) {
    if ($(that).closest("div.table-column").find('.IsMarkUp').is(":checked") || $(that).closest("div.table-column").find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest("div.table-column").find('.fleetRate').val(0.00);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest("div.table-column").find('.listFleetCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest("div.table-column").find('.listFleetCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest("div.table-column").find(".fleetHours").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest("div.table-column").find("#FleetPOListIds") != undefined && $(that).closest("div.table-column").find("#EquipmentsPOListIds") == '') {
        itemId = $(that).closest("div.table-column").find("#FleetPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest("div.table-column").find("#FleetPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest("div.table-column").find(".itemId").val();
        purchaseOrderId = $(that).closest("div.table-column").find(".PoId").val();
    }

    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest("div.table-column").find('.fleetRate').val(0.00);
        $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        return;
    }

    var subCusId = $("#SubCustomerId").val();
    if (subCusId != undefined && subCusId > 0)
        supId = subCusId;

    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetEquipmentItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest("div.table-column").find('.fleetRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest("div.table-column").find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest("div.table-column").find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest("div.table-column").find('.fleetRate').val(0.00);
                $(that).closest("div.table-column").find(".IsTaxApply").prop("checked", false);
                $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
                $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
            }
            JobClassTaxableMV(that, JobClassType);
            ItemTotalMV(that);
        },
        error: function (e) {
            $(that).closest("div.table-column").find('.fleetRate').val(0.00);
            $(that).closest("div.table-column").find(".IsTaxApply").attr('checked', false);
            $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0);
            $(that).closest("div.table-column").find(".txtTaxAmount").val(0);
        }
    });
}

function CalculationTaxesPOSMV(that, isPlaces = false, typE) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest("div.table-column").parent().find('.UOMType').val() != undefined) {
        if ($(that).closest("div.table-column").parent().find('.UOMType').val().toLowerCase() == 'count') {
            var fqty = Math.trunc($(that).closest("div.table-column").parent().find('.qty').val());
            $(that).closest("div.table-column").parent().find('.qty').val(fqty);
        }
    }

    // Check Enter Value is PO Same or Not
    var Poid = $(that).closest("div.table-column").parent().parent().find(".PoId").val();
    var jobticketDetailId = $(that).closest("div.table-column").parent().parent().find(".jobticketDetailId").val();
    var Hours = $(that).closest("div.table-column").parent().find(".qty").val();
    var ItemId = $(that).closest("div.table-column").parent().parent().find(".itemId").val()

    var IsAsset = $(that).closest("div.table-column").parent().parent().find(".IsAsset").val();
    var uomTypeId = $(that).closest("div.table-column").parent().find('.listEquipCharges').val()
    if (IsAsset != undefined && IsAsset.toLowerCase() == "false") {
        var _url = '/JobTicket/MatchPOReceiveQuantity';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { itemId: ItemId, poId: Poid, type: typE, detailId: jobticketDetailId, uomTypeId: uomTypeId },
            async: false,
            success: function (res) {
                if (res.Code == 200) {
                    var type = typE == 2 ? 'Fleet' : typE == 3 ? 'Equipment' : typE == 4 ? 'Haul' : typE == 5 ? 'Service' : typE == 2 ? 'Material' : 'Fleet';
                    var jtUsedQty = getSumOfQty(Poid, ItemId, type);
                    jtUsedQty = isNaN(jtUsedQty) ? 0 : jtUsedQty;
                    res.Data.TotalQty = parseFloat(res.Data.TotalQty) + parseFloat(jtUsedQty);
                    res.Data.POQty = parseFloat(res.Data.POQty) + parseFloat(jtUsedQty);
                    //if (parseFloat(Hours) > parseFloat(res.Data.Data)) {
                    //    toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                    //    $(that).closest('tr').find('.qty').val(parseFloat(res.Data.Data).toFixed(2));
                    //}
                    if (res.Data.MeasureTypeName != "Time") {
                        if (res.Data.RecurringType == 2) {
                            if (parseFloat(Hours) > parseFloat(res.Data.TotalQty)) {
                                toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                                $(that).closest("div.table-column").parent().parent().find(".qty").val(parseFloat(res.Data.POQty).toFixed(2));
                            }
                        }
                        else if (parseFloat(Hours) > parseFloat(res.Data.POQty)) {
                            toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                            $(that).closest("div.table-column").parent().parent().find(".qty").val(parseFloat(res.Data.POQty).toFixed(2));
                        }
                    }
                } else {
                    $(that).closest("div.table-column").parent().parent().find(".qty").val(0);
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data");*/
            }
        });
    }

    var Rate = $(that).closest("div.table-column").parent().parent().find(".employeeRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
    $(that).closest("div.table-column").parent().parent().find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest("div.table-column").parent().parent().find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxableMV(that, JobClassType);

    ItemTotalEqupmentMV(that);
}

function getSumOfQty(poId, itemId, type) {
    let sumQty = 0;

    $.each(deletedItems, function (index, item) {
        if (item.poId === poId && item.itemId === itemId && item.type === type) {
            sumQty += item.qty;
        }
    });

    return sumQty;
}

function RemovePoItemRowMV(that, id) {
    var poId = $(that).closest("div.table-column").find('.PoId').val();

    //if ($(that).closest('tr').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('tr').find('option:selected').attr("data-isasset") == 'True') {
    //    $(that).closest('tr').remove();
    //    return;
    //}

    if (poId == '00000000-0000-0000-0000-000000000000') {
        var $row = $(that).closest('.container-fluid');
        var index = $row.find('select.form-control.ServicesPOListIds.po-dropdown.select2-services').data('index');
        $row.remove();
        $(`.image-upload-row[data-index="${index}"]`).remove();
        //$(that).closest("div.table-column").parent().remove();
        return;
    }

    if (id != undefined) {
        if (id == 'EquipmentsPOListIds') {
            var itemId = $(that).closest("div.table-column").find(".itemId").val();
            var purchaseId = $(that).closest("div.table-column").find("#hdnPOId").val();
            var quantity = $(that).closest("div.table-column").find(".usedQty").val();

            var ponID = $(that).closest("div.table-column").find('#EquipmentsPOListIds').val();
            var poName = $(that).closest("div.table-column").find('#EquipmentsPOListIds option:selected').text();
            var isasset = $(that).closest("div.table-column").find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest("div.table-column").find('#hdnPOId').val() + ',' + $(that).closest("div.table-column").find('#hdnEquipmentId').val();
                poName = $(that).closest("div.table-column").find('td').eq(0).text();
                isasset = $(that).closest("div.table-column").find('.IsAsset').val().toLowerCase();
            }
            equipmentPoList = equipmentPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            equipmentPoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest("div.table-column").find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Equipment', qty: quantity });
        }
        else if (id == 'FleetPOListIds') {
            var itemId = $(that).closest("div.table-column").find(".itemId").val();
            var purchaseId = $(that).closest("div.table-column").find("#hdnPOId").val();
            var quantity = $(that).closest("div.table-column").find(".usedQty").val();
            var ponID = $(that).closest("div.table-column").find('#FleetPOListIds').val();
            var poName = $(that).closest("div.table-column").find('#FleetPOListIds option:selected').text();
            var isasset = $(that).closest("div.table-column").find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest("div.table-column").find('#hdnPOId').val() + ',' + $(that).closest("div.table-column").find('#hdnFleetId').val();
                poName = $(that).closest("div.table-column").find('td').eq(0).text();
                isasset = $(that).closest("div.table-column").find('.IsAsset').val().toLowerCase();
            }
            fleetPoList = fleetPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            fleetPoList.push({ value: ponID, Text: poName, IsAsset: isasset });
            var detailid = $(that).closest("div.table-column").find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Fleet', qty: quantity });
        }
        else if (id == 'HaulPOListIds') {
            var itemId = $(that).closest("div.table-column").find(".itemId").val();
            var purchaseId = $(that).closest("div.table-column").find("#hdnPOId").val();
            var quantity = $(that).closest("div.table-column").find(".usedQty").val();
            var ponID = $(that).closest("div.table-column").find('#HaulPOListIds').val();
            var poName = $(that).closest("div.table-column").find('#HaulPOListIds option:selected').text();
            var isasset = $(that).closest("div.table-column").find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest("div.table-column").find('#hdnPOId').val() + ',' + $(that).closest("div.table-column").find('#hdnHaulId').val();
                poName = $(that).closest("div.table-column").find('td').eq(0).text();
                isasset = $(that).closest("div.table-column").find('.IsAsset').val().toLowerCase();
            }
            haulPoList = haulPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            haulPoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest("div.table-column").find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Haul', qty: quantity });
        }
        else if (id == 'ServicesPOListIds') {
            var $row = $(that).closest('.container-fluid');
            var itemId = $(that).closest("div.table-column").find(".itemId").val();
            var purchaseId = $(that).closest("div.table-column").find("#hdnPOId").val();
            var quantity = $(that).closest("div.table-column").find(".usedQty").val();
            var ponID = $(that).closest("div.table-column").find('.ServicesPOListIds').val();
            var poName = $(that).closest("div.table-column").find('.ServicesPOListIds option:selected').text();
            var isasset = $(that).closest("div.table-column").find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest("div.table-column").find('#hdnPOId').val() + ',' + $(that).closest("div.table-column").find('#hdnServicesId').val();
                poName = $(that).closest("div.table-column").find('td').eq(0).text();
                isasset = $(that).closest("div.table-column").find('.IsAsset').val().toLowerCase();
            }
            servicePoList = servicePoList.filter(function (elem) {
                return elem.value != ponID;
            });
            servicePoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest("div.table-column").find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Service', qty: quantity });

            var index = $row.attr('data-index');
            if (serviceFiles[index] != null)
                serviceFiles[index] = [];
            $row.remove();
            $(`.mobileviewjtservice`)
                .find(`.image-upload-row[data-index="${index}"]`)
                .remove();
        }
        else if (id == 'MaterialPOListIds') {
            var itemId = $(that).closest("div.table-column").find(".itemId").val();
            var purchaseId = $(that).closest("div.table-column").find("#hdnPOId").val();
            var quantity = $(that).closest("div.table-column").find(".usedQty").val();
            var ponID = $(that).closest("div.table-column").find('#MaterialPOListIds').val();
            var poName = $(that).closest("div.table-column").find('#MaterialPOListIds option:selected').text();
            var isasset = $(that).closest("div.table-column").find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest("div.table-column").find('#hdnPOId').val() + ',' + $(that).closest("div.table-column").find('#hdnMaterialId').val();
                poName = $(that).closest("div.table-column").find('td').eq(0).text();
                isasset = $(that).closest("div.table-column").find('.IsAsset').val().toLowerCase();
            }
            materialPoList = materialPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            materialPoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest("div.table-column").find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Material', qty: quantity });
        }
    }

    $(that).closest("div.table-column").parent().remove();

    //var _url = '/JobTicket/GetPONameById';
    //$.ajax({
    //    url: _url,
    //    type: 'POST',
    //    dataType: 'json',
    //    data: { poId: poId },
    //    success: function (res) {

    //    },
    //    error: function () {
    //        /*toastr.error("Error while inserting data");*/
    //    }
    //});
}

function RemoveRowMV(that, id) {
    var poId = $(that).closest("div.table-column").closest('tr').find('.PoId').val();
    var _url = '/JobTicket/GetPONameById';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { poId: poId },
        success: function (res) {
            if (id != undefined) {
                if ($('#' + id + '').find("option[value='" + poId.toUpperCase() + "']").length <= 0) {
                    $('#' + id + '').append("<option value='" + res.Data.Value + "'>" + res.Data.Text + "</option>");
                    $('#' + id + '').trigger("chosen:updated");
                }
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });

    $(that).closest("div.table-column").parent().remove();
};

function ItemTotalMV(that) {
    // IsTax Apply Calculation
    if ($(that).closest("div.table-column").find(".IsTaxApply").is(":checked")) {

        var Hours = $(that).closest("div.table-column").find(".fleetHours").val();
        var Rate = $(that).closest("div.table-column").find(".fleetRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest("div.table-column").find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest("div.table-column").find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest("div.table-column").find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest("div.table-column").find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest("div.table-column").find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest("div.table-column").find(".fleetHours").val()) * parseFloat($(that).closest("div.table-column").find(".fleetRate").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest("div.table-column").find(".fleetHours").val()) * parseFloat($(that).closest("div.table-column").find(".fleetRate").val());
    }
    $(that).closest("div.table-column").find(".ttlItem").val(ttl.toFixed(2))
}

function CalculationTaxesServiceMV(that, isPlaces = false, typE) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest('.container-fluid').find('.UOMType').val() != undefined) {
        if ($(that).closest('.container-fluid').find('.UOMType').val().toLowerCase() == 'count') {
            var fqty = Math.trunc($(that).closest('.container-fluid').find('.qty').val());
            $(that).closest('.container-fluid').find('.qty').val(fqty);
        }
    }

    // Check Enter Value is PO Same or Not
    var Poid = $(that).closest('.container-fluid').parent().find(".PoId").val();
    var jobticketDetailId = $(that).closest('.container-fluid').parent().find(".jobticketDetailId").val();
    var Hours = $(that).closest('.container-fluid').find(".qty").val();
    var ItemId = $(that).closest('.container-fluid').parent().find(".itemId").val()

    var IsAsset = $(that).closest('.container-fluid').parent().find(".IsAsset").val();
    var uomTypeId = $(that).closest('.container-fluid').find('.listEquipCharges').val()
    if (IsAsset != undefined && IsAsset.toLowerCase() == "false") {
        var _url = '/JobTicket/MatchPOReceiveQuantity';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { itemId: ItemId, poId: Poid, type: typE, detailId: jobticketDetailId, uomTypeId: uomTypeId },
            async: false,
            success: function (res) {
                if (res.Code == 200) {
                    var type = typE == 2 ? 'Fleet' : typE == 3 ? 'Equipment' : typE == 4 ? 'Haul' : typE == 5 ? 'Service' : typE == 2 ? 'Material' : 'Fleet';
                    var jtUsedQty = getSumOfQty(Poid, ItemId, type);
                    jtUsedQty = isNaN(jtUsedQty) ? 0 : jtUsedQty;
                    res.Data.TotalQty = parseFloat(res.Data.TotalQty) + parseFloat(jtUsedQty);
                    res.Data.POQty = parseFloat(res.Data.POQty) + parseFloat(jtUsedQty);
                    //if (parseFloat(Hours) > parseFloat(res.Data.Data)) {
                    //    toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                    //    $(that).closest('tr').find('.qty').val(parseFloat(res.Data.Data).toFixed(2));
                    //}
                    if (res.Data.MeasureTypeName != "Time") {
                        if (res.Data.RecurringType == 2) {
                            if (parseFloat(Hours) > parseFloat(res.Data.TotalQty)) {
                                toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                                $(that).closest('.container-fluid').parent().find(".qty").val(parseFloat(res.Data.POQty).toFixed(2));
                            }
                        }
                        else if (parseFloat(Hours) > parseFloat(res.Data.POQty)) {
                            toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                            $(that).closest('.container-fluid').parent().find(".qty").val(parseFloat(res.Data.POQty).toFixed(2));
                        }
                    }
                } else {
                    $(that).closest('.container-fluid').parent().find(".qty").val(0);
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data");*/
            }
        });
    }

    var Rate = $(that).closest('.container-fluid').parent().find(".employeeRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
    $(that).closest('.container-fluid').parent().find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest('.container-fluid').parent().find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxableServiceMV(that, JobClassType);

    ItemTotalServiceMV(that);
}


function ItemTotalServiceMV(that) {
    // IsTax Apply Calculation
    if ($(that).closest('.container-fluid').find(".IsTaxApply").is(":checked")) {

        var Hours = $(that).closest('.container-fluid').find(".qty").val();
        var Rate = $(that).closest('.container-fluid').find(".employeeRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest('.container-fluid').find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest('.container-fluid').find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest('.container-fluid').find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest('.container-fluid').find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest('.container-fluid').find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest('.container-fluid').find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest('.container-fluid').find(".employeeRate").val()) * parseFloat($(that).closest('.container-fluid').find(".qty").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest('.container-fluid').find(".employeeRate").val()) * parseFloat($(that).closest('.container-fluid').find(".qty").val());
    }
    $(that).closest('.container-fluid').find(".ttlItem").val(ttl.toFixed(2))
}

function JobClassTaxableServiceMV(that, JobClassType) {
    if (JobClassType.toLowerCase() == "no") {
        $(that).closest('.container-fluid').find('.IsTaxApply').attr("disabled", "disabled");
        $(that).closest('.container-fluid').find('.IsTaxApply').attr("checked", false);
        $(that).closest('.container-fluid').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('.container-fluid').find(".txtTaxAmount").val(0);
    }
}

$(document).ready(function () {
    $('.employeeRate').trigger('change');
});