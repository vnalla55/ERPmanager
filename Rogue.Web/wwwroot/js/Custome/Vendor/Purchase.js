function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ClearSearchPOList() {
    $("#SearchText").val('');
    ClearAllFilters("PurchaseOrderGrid");
}

function SearchPOList() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#PurchaseOrderGrid").data("kendoGrid").dataSource.page(1);
    }
}

function StatusFilterPOList(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "PurchaseOrder/StatusFilters"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilterInv(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "PurchaseOrder/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchPOList();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("PurchaseOrderGrid");
}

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

$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})
$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(function () {
    $("body").delegate('#datetimepicker1, #datetimepicker2, #datetimepicker3', "focusin", function () {
        $(this).datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });
});

function UploadInvoice(id, PoAmount, Amount, invId, invNo, serviceDate) {
    if (invNo == "null") {
        invNo = "";
    }
    if (serviceDate == "null") {
        serviceDate = null;
    }
    if (Amount == "0")
        Amount = PoAmount;
    var _url = '/Vendor/PurchaseOrder/UploadInvoice';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id, amount: Amount, invoiceId: invId, invoiceNo: invNo, serviceDate: serviceDate },
        success: function (result) {
            $("#UploadINV").modal('show');
            $("#UploadINV .modal-body").html(result);
            $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                format: 'MM/DD/YYYY'
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

$(document).on("submit", "#frmInvoice", function (e) {
    InvoiceValidation();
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
                window.location.href = "/Vendor/PurchaseOrder/Index";
                $("#Comment .modal-body #txtComment").text('');
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.error("Server get error response.", "Error");
        }
    });
    return false;
});

function InvoiceValidation() {
    $("#frmInvoice").validate({
        rules: {
            InvoiceAmount: { required: true, min: 1 },
            InvoiceNo: { required: true },
            DocumentFile: { required: true }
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

function GetCommentDetail(Id, PoNo,InvNo) {
    var _url = '/Vendor/PurchaseOrder/GetCommentDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, poNo: PoNo, invNo: InvNo },
        success: function (result) {
            $("#CommentDetail").modal('show');
            $("#CommentDetail .modal-title").html("Invoice Comments");
            $("#CommentDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function ShowComent(comment) {
    $("#Comment").modal('show');
    $("#Comment .modal-body #txtComment").html(comment);
}

$(document).on("submit", "#formAddComment", function (e) {
    AddCommentValidation();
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
                window.location.href = "/Vendor/PurchaseOrder/Index";
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.error("Server get error response.", "Error");
        }
    });
    return false;
});

function AddCommentValidation() {
    $("#formAddComment").validate({
        rules: {
            Comment: { required: true }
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

$(document).on("click", "#btnAddCmnt", function (e) {
    $("#UploadINV").modal('hide');
    var InvoiceId = $("#hdnInvoiceId").val();
    $("#AddComment").modal('show');
    $("#AddComment .modal-body #InvoiceId").val(InvoiceId);
});


function AddComment(id) {
    $("#UploadINV").modal('hide');
    var InvoiceId = id;
    $("#AddComment").modal('show');
    $("#AddComment .modal-body #InvoiceId").val(InvoiceId);
}