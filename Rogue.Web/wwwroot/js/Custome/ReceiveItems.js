$(document).ready(function () {
    $(function () {
        $('#datetimentecker1,#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });

    $(document).on("click", "#btnAddNewItem", function () {
        var Val = $('#PurchaseOrderId').val();
        var rowCount = $('.data-item').length;
        if (Val != undefined && Val != "") {
            var _url = '/PurchaseOrder/AddReceiveItemsDetails';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { purchaseOrerId: Val },
                success: function (result) {
                    $('#tblItems tbody').append(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
        else {
        }
    });

    $(document).on("submit", "#formReceiveItems", function (e) {
        ReceiptValidation();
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
                    //window.location.href = "Index";
                    window.location.href = "Edit?purchaseOrderId=" + $('#PurchaseOrderId').val() + "&isListlocation=Yes#parentHorizontalTab3";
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
});

function ReceiptValidation() {

    $("#formReceiveItems").validate({
        rules: {
            ReceiptNo: { required: true },
            ReceiveDate: { required: true }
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
    jQuery.validator.addClassRules("itemDes", {
        required: true,
    });
    jQuery.validator.addClassRules("POItemPlaces", {
        required: true,
        min:1
    });
}

function SetTotalQty(that) {

    var itemId = $(that).closest("tr").find(".itemDes").val();

    var selectdItemID = 0;
    if (itemId != "" && itemId != undefined && itemId != "00000000-0000-0000-0000-000000000000") {
        selectdItemID = $('#tblItems .itemDes').filter(function () { return this.value == itemId }).length;
        if (selectdItemID > 1) {
            toastr.info("Please select different Item.", "Validation");
            $(that).closest("tr").find(".itemDes").val($(".itemDes option:first").val());
            $(that).closest("tr").find(".itemDes").focus();
            return;
        }
    }



    var totalQty = $(that).closest('tr').find('.itemDes option:selected').attr("attr-qty")
    var remainigQty = $(that).closest('tr').find('.itemDes option:selected').attr("attr-remqty")
    $(that).closest('tr').find('.itemCodeId').val($(that).val());
    if (parseFloat(totalQty) > 0) {
        $(that).closest('tr').find('.ttlQty').val(parseFloat(totalQty).toFixed(2));
    }
    else {
        $(that).closest('tr').find('.ttlQty').val(0.00)
    }
    if (parseFloat(remainigQty) > 0) {
        $(that).closest('tr').find('.ttlRecQty').val(parseFloat(remainigQty).toFixed(2));
        $(that).closest('tr').find('.remainingQty').val(parseFloat(remainigQty).toFixed(2));
    }
    else {
        $(that).closest('tr').find('.ttlRecQty').val(0.00);
        $(that).closest('tr').find('.remainingQty').val(0.00);
    }
}

function DeletePOItem(that) {
    $(that).closest('tr').remove();
}

function GoBack() {
    window.location.href = "Edit?purchaseOrderId=" + $('#PurchaseOrderId').val() + "&isListlocation=Yes#parentHorizontalTab3";
}

