
$(document).ready(function () {

    $(document).on("click", "#btnExportVendorContacts", function () {
        var Id = $('#Id').val();
        var _url = '/Vendor/General/ExportVendorContacts?Id=' + Id;
        window.location.href = _url;
    });

    $(document).on("change", "#BillingAddressStateId", function (e) {
        var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#BillingAddressCountyId").empty();
                    $("#BillingAddressCountyId").append("<option value>-- Select --</option>");
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#BillingAddressCountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#BillingAddressCountyId").empty();
                    $("#BillingAddressCountyId").append("<option value>-- Select --</option>");
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#BillingAddressCountyId", function (e) {
        var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#BillingAddressCityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#PhysicalAddressStateId", function (e) {
        var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#PhysicalAddressCountyId").empty();
                    $("#PhysicalAddressCountyId").append("<option value>-- Select --</option>");
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#PhysicalAddressCountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#PhysicalAddressCountyId").empty();
                    $("#PhysicalAddressCountyId").append("<option value>-- Select --</option>");
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#PhysicalAddressCountyId", function (e) {
        var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#PhysicalAddressCityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });


    $(document).on("submit", "#formVendor", function (e) {
        VendorValidation();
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

    $(document).on("click", "#btnAddVendorContact", function () {
        var _url = '/ManageVendor/AddVendorContact';
        $.ajax({
            url: _url,
            type: 'GET',
            success: function (result) {
                $('#tblVendorContacts tbody').append(result)
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });

    $(document).on("click", "#btnAddItem", function () {
        var _url = 'Vendor/General/AddVendorItem';
        $.ajax({
            url: 'General/AddVendorItem',
            type: 'POST',
            success: function (result) {
                $('#tblVendorItem').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $("#VendorId").change(function () {
        SearchVendor();
    });

});

$(document).on("change", ".ddlVCState", function (e) {
    var currentrow = $(this).closest('.data-item');
    var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                currentrow.find(".ddlVCCounty").empty();
                currentrow.find(".ddlVCCounty").append("<option value>-- Select --</option>");
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        currentrow.find(".ddlVCCounty").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                currentrow.find(".ddlVCCounty").empty();
                currentrow.find(".ddlVCCounty").append("<option value>-- Select --</option>");
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".ddlVCCounty", function (e) {
    var currentrow = $(this).closest('.data-item');
    var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        currentrow.find(".ddlVCCity").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

function GetItemDetails(that) {
    var ItemId = $(that).val();
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { itemCodeID: ItemId },
        url: 'General/GetItemDetails',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find('.ItemClassName').html(res.data.VendorItemDetailsViewModel.ItemClassName);
                $(that).closest('tr').find('.RentalUnitName').html(res.data.VendorItemDetailsViewModel.RentalUnitName);
                $(that).closest('tr').find('.PurchaseUnitName').html(res.data.VendorItemDetailsViewModel.PurchaseUnitName);
                $(that).closest('tr').find('.LeaseUnitName').html(res.data.VendorItemDetailsViewModel.LeaseUnitName);
                $(that).closest('tr').find('.TaxAndAdditionalCharges').html(res.data.VendorItemDetailsViewModel.TaxAndAdditionalCharges);
                $(that).closest('tr').find('.ApprovedStatus').html(res.data.VendorItemDetailsViewModel.ApprovedStatusText);

                $(that).closest('tr').find('.txtItemCodeId').val(res.data.VendorItemDetailsViewModel.ItemCodeId);
                $(that).closest('tr').find('.txtItemdescription').val(ItemId);
                $(that).closest('tr').find('.txtItemClassName').val(res.data.VendorItemDetailsViewModel.ItemClassName);
                $(that).closest('tr').find('.txtRentalUnitName').val(res.data.VendorItemDetailsViewModel.RentalUnitName);
                $(that).closest('tr').find('.txtPurchaseUnitName').val(res.data.VendorItemDetailsViewModel.PurchaseUnitName);
                $(that).closest('tr').find('.txtLeaseUnitName').val(res.data.VendorItemDetailsViewModel.LeaseUnitName);
                $(that).closest('tr').find('.txtTaxAndAdditionalCharges').val(res.data.VendorItemDetailsViewModel.TaxAndAdditionalCharges);
                $(that).closest('tr').find('.txtApprovedStatus').val(res.data.VendorItemDetailsViewModel.ApprovedStatus);

                $.ajax({
                    url: 'General/GetPriceRateDetails',
                    type: 'POST',
                    data: { model: res.data.ItemPriceCostInfoViewModel },
                    success: function (result) {
                        $('#tblPriceRates').append(result);
                    },
                    error: function (jqXHR) {
                    },
                    complete: function (jqXHR, status) {
                    }
                });
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}

function RemoveRowItem(that) {
    var id = $(that).closest('tr').find('.txtItemCodeId').val();
    var priceCostRow = $("#tblPriceRates .Id" + id);
    $(priceCostRow).closest('tr').remove();
    $(that).closest('tr').remove();
};

function RemoveRow(that) {
    $(that).closest('tr').remove();
};

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    var VendorId = document.getElementById('VendorId').value;
    return {
        SearchText: SearchText,
        itemClassId: VendorId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function deleteVendorRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageVendor/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#VendorListGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function StatusFilterList(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ManageVendor/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ClearSearch() {
    $("#SearchText").val('');
    $("#VendorId").val('');
    ClearAllFilters("VendorListGrid");
}

function SearchVendor() {
    $("#VendorListGrid").data("kendoGrid").dataSource.page(1);
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchVendor();
    }
});

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        //$("#" + gridName).data("kendoGrid").dataSource.read();
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}

function RemoveRow(that) {
    $(that).closest('tr').remove();
};


function VendorValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formVendor").validate({
        rules: {
            //VendorID: { required: true },
            //VendorName: { required: true },
            //Status: { required: true }

            VendorID: { required: true, maxlength: 100 },
            VendorName: { required: true, maxlength: 100 },
            Status: { required: true },
            Email: { required: true, email: true, maxlength: 100 },
            Password: { required: true, maxlength: 150 },
            Web: { maxlength: 100 },
            Phone1: { maxlength: 10, regex: "^[0-9]{10}$"},
            Phone2: { maxlength: 10, regex: "^[0-9]{10}$"},
            Fax: { maxlength: 50 },
            AccountReference: { maxlength: 50 },
            BillingAddressZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
            PhysicalAddressZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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
    jQuery.validator.addClassRules("txtVCCompanyName", {
        maxlength: 150
    });
    jQuery.validator.addClassRules("txtVCName", {
        required: true,
        maxlength: 200
    });
    jQuery.validator.addClassRules("txtVCPhone", {
        required: true,
        maxlength: 20
    });
    jQuery.validator.addClassRules("txtVCEmail", {
        email: true,
        maxlength: 100
    });
    jQuery.validator.addClassRules("txtVCJobTitle", {
        maxlength: 200
    });
    jQuery.validator.addClassRules("ddlVCNotification", {
        maxlength: 5
    });
}

function VendorApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    var statuscode = 2;
    var _url = '/ManageVendor/VendorApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function VendorReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        return;
    }
    var statuscode = 3;
    var _url = '/ManageVendor/VendorApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    if (txtReason == "" || txtReason == undefined || txtReason == null) {
        toastr.info("Please enter reject reason.", "Validation");
        return false;
    }
    var Id = $("#id").val();
    var statuscode = 3;
    var _url = '/ManageVendor/VendorApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common").modal('hide');
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});

function SearchContact() {
    var value = $("#SearchTextContact").val().toLowerCase();
    $("#tblVendorContacts tr").filter(function () {
        $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
    });
}
$("#SearchTextContact").keypress(function (event) {
    if (event.which == 13) {
        event.preventDefault();
        SearchContact();
    }

});
function ClearContactSearch() {
    $("#SearchTextContact").val('');
    SearchContact();
}

function ShowImagePreview(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            /*$('#fileName').val(input.files[0].name);*/
            $(input).closest('tr').find(".fileName").val(input.files[0].name);
        };
        reader.readAsDataURL(input.files[0]);
    }
}


function GetDetails(VendorId, ItemCodeId, ItemName) {
    var _url = '/Vendor/General/GetVendorUnitList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { vendorId: VendorId, itemCodeId: ItemCodeId, itemName: ItemName },
        success: function (result) {
            $("#ItemDetail").modal('show');
            $("#ItemDetail .modal-title").html("Item Unit Details");
            $("#ItemDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function GetTaxDetails(VendorId, ItemCodeId, ItemName) {
    var _url = '/Vendor/General/GetVendorItemTaxesList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { vendorId: VendorId, itemCodeId: ItemCodeId, itemName: ItemName },
        success: function (result) {
            $("#ItemDetail").modal('show');
            $("#ItemDetail .modal-title").html("Item Tax Details");
            $("#ItemDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}
