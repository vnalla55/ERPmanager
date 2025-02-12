

$(document).ready(function () {

      $(document).on("click", ".AddUOM", function (e) {
        var vendorId = $('#Id').val();
          var _url = '/ManageVendor/AddPriceCost';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { vendorId: vendorId },
            success: function (result) {
                $("#AddUOMPopUp").modal('show');
                $("#AddUOMPopUp .modal-title").html("Add Price Cost");
                $("#AddUOMPopUp .modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
      });


    $(document).on("submit", "#formVendorPriceCost", function (e) {
        VendorUOMPriceValidation();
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
                if (res != undefined && res.Code == 200 && res.Data != null) {
                    $("#AddUOMPopUp").modal('hide');
                    toastr.success(res.Message, 'Success');
                    $('#VendorItemUOMGrid').data('kendoGrid').dataSource.read();
                }
                else {
                    toastr.error(res.Message, 'Error');
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Error");
            }
        });
        return false;
    });


});

function ReadParamTransportPriceSheet() {
    var SearchText = document.getElementById('SearchTextVID').value;
    var vendorId = $("#Id").val();
    return {
        SearchText: SearchText,
        vendorId: vendorId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}


function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function VendorUOMPriceValidation() {
    $("#formVendorPriceCost").validate({
        rules: {
            ItemCodeId: { required: true },
            UOMforCustomerAndVendorId: { required: true },
            Price: { required: true }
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

function EditPriceCost(id) {
    var _url = '/ManageVendor/EditPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { priceCostInfoId: id },
        success: function (result) {
            $("#AddUOMPopUp").modal('show');
            $("#AddUOMPopUp .modal-title").html("Edit Price Cost");
            $("#AddUOMPopUp .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SearchVendorItemDetail() {
    if (document.getElementById('SearchTextVID').value != null && document.getElementById('SearchTextVID').value.trim() != '') {
        $("#VendorItemUOMGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchTextVID").keypress(function (event) {
    if (event.which == 13) {
        SearchVendorItemDetail();
    }
});

function ClearSearchVendorItemDetail() {
    $("#SearchTextVID").val('');
    ClearAllFilters("VendorItemUOMGrid");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}



function VendorItemUOMDetailApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#lblReason").text("Approve Reason ")
        $("#modal-common .modal-title").text("Approve Reason");
        return;
    }
    var statuscode = 2;
    var _url = '/ManageVendor/ApproveRejectItemPriceCostInfo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorItemUOMGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function VendorItemUOMDetailReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        return;
    }
    var statuscode = 3;
    var _url = '/ManageVendor/ApproveRejectItemPriceCostInfo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorItemUOMGrid').data('kendoGrid').dataSource.read();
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
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#id").val();
   
    var _url = '/ManageVendor/ApproveRejectItemPriceCostInfo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorItemUOMGrid').data('kendoGrid').dataSource.read();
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

function deleteVendorItemUOMDetailRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageVendor/DeletePriceCostInfo?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#VendorItemUOMGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}
