$(document).ready(function () {
    var ocrData = new Array();

    $(".form-control").droppable({
        tolerance: 'pointer'
    });

    $(".select2").droppable({
        tolerance: 'pointer'
    });

    $('.datetimepicker1').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });
    $('.datetimepicker2').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });

    $('#frmBillInvoiceSave').on('drop', '.form-control , .select2', function (event, ui) {
        var data = {};
        var $destination = $('#' + event.target.getAttribute('id'));
        var value = '';

        data.childField = new Array()

        if ($destination.attr('id') != undefined) {
            $('body #' + $destination.attr('id')).each(function () {
                $(this).val('');
            });
        }

        if ($('span.span-selected').length > 0) {
            $('span.span-selected').not('span.ui-draggable-dragging').each(function () {
                value += $(this).text();
                var innerData = {};
                innerData.left = $(this).position().left.toFixed(2);
                innerData.Top = $(this).position().top.toFixed(2);
                data.childField.push(innerData);
            });
        }
        else {

            value = $('#' + ui.draggable.attr('id')).text();
            var innerData = {};
            innerData.left = $('#' + ui.draggable.attr('id')).position().left.toFixed(2);
            innerData.Top = $('#' + ui.draggable.attr('id')).position().top.toFixed(2);
            data.childField.push(innerData);
        }

        if ($destination.attr('id') == undefined) {
            ocrData = ocrData.filter(function (obj) {
                return obj.DestinationField !== $(this).prev('select').attr('id');
            });
            data.DestinationField = $(this).prev('select').attr('id');
            select2_search($($('#' + $(this).prev('select').attr('id'))), value.trim());
        }
        else {
            ocrData = ocrData.filter(function (obj) {
                return obj.DestinationField !== $destination.attr('id');
            });
            data.DestinationField = $destination.attr('id');
            $('body #' + $destination.attr('id')).each(function () {
                $(this).val(value.trim());
            });
        }

        $('span.span-selected').each(function () {
            $(this).removeClass('span-selected');
        });

        ocrData.push(data);
    });

    /*$(".MainDiv").addClass("d-none");*/
    var file = $(".maillist li.active #fileName").val();
    GetAllTextBounding(file);
    //var _url = '/Bills/GenerateInvoice';
    //$.ajax({
    //    url: _url,
    //    type: 'POST',
    //    data: { ImagePath: file },
    //    success: function (result) {
    //        $(".MainDiv").first().find('.invoiceDetail').append(result);
    //        $(".form-control").droppable({
    //            tolerance: 'pointer'
    //        });

    //        $(".select2").droppable({
    //            tolerance: 'pointer'
    //        });

    //        $('.datetimepicker1').datetimepicker({
    //            useCurrent: false,
    //            format: 'MM/DD/YYYY'
    //        });
    //        $('.datetimepicker2').datetimepicker({
    //            useCurrent: false,
    //            format: 'MM/DD/YYYY'
    //        });
    //        GetAllTextBounding(file);
    //        $(".MainDiv").first().removeClass("d-none");
    //    },
    //    error: function (jqXHR) {
    //    },
    //    complete: function (jqXHR, status) {
    //    }
    //});

    $(document).on("click", "#btnAddNewItem", function (e) {
    /*$("#btnAddNewItem").click(function () {*/
        var vendorId = parseInt($(this).attr("attr-vendorid"));

        if (vendorId == NaN || vendorId == '' || vendorId < 0) {
            return;
        }
        var mainDiv = "div_" + $(this).siblings('.mainDivId').val();

        /*$('#' + mainDiv + ' .PaymentCycleId').empty();*/

        if ($('#' + mainDiv + ' .PaymentCycleId').val() == '') {
            toastr.info("Please select terms.", "Info");
            return;
        }

        var term = $('#' + mainDiv + ' .PaymentCycleId :selected').text();
        var regex = /\d+/;
        var paymentTerms = term.match(regex)

        var count = $('#' + mainDiv + '#tblItems #tblItemsBody tr').length + 1;
        var _url = '/Bills/AddNewItemInBillDetail';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { vendorId: vendorId, term: paymentTerms, count: count },
            success: function (result) {
                $('#' + mainDiv + ' #tblItems #tblItemsBody').append(result);
                $('.datetimepicker1').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY'
                });
                $('.datetimepicker2').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY'
                });
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("drop", ".vendorName", function (e) {
        if ($(this).val() == '')
            return;
        var that = this;
        var fileName = $(this).siblings('.invoiceFileName').val();
        var vendorName = $(this).val();
        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { vendorName: vendorName, imagePath: fileName },
            url: '/Bills/GetVendorDetail',
            success: function (response) {

                var mainDiv = "div_" + $(that).siblings('.invoiceFileName').val();
                $('#' + mainDiv + ' #btnAddNewItem').attr("attr-vendorid", response.Data.VendorId);

                $('#' + mainDiv + ' .PaymentCycleId').empty();
                $('#' + mainDiv + ' .PaymentCycleId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPaymentCycle.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPaymentCycle.length; i++) {
                        $('#' + mainDiv + ' .PaymentCycleId').append("<option value='" + response.Data.ListOfPaymentCycle[i].Value + "'>" + response.Data.ListOfPaymentCycle[i].Text + "</option>");
                    }
                }

                $('#' + mainDiv + ' .PurchaseOrderId').empty();
                $('#' + mainDiv + ' .PurchaseOrderId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPurchaseNo.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPurchaseNo.length; i++) {
                        $('#' + mainDiv + ' .PurchaseOrderId').append("<option value='" + response.Data.ListOfPurchaseNo[i].Value + "'>" + response.Data.ListOfPurchaseNo[i].Text + "</option>");
                    }
                }

                $('#' + mainDiv + ' .lstSalesTax').empty();
                $('#' + mainDiv + ' .lstSalesTax').append("<option value>-- Select --</option>");
                if (response.Data.ListOfSalesTax.length > 0) {
                    for (var i = 0; i < response.Data.ListOfSalesTax.length; i++) {
                        $('#' + mainDiv + ' .lstSalesTax').append("<option value='" + response.Data.ListOfSalesTax[i].Value + "'>" + response.Data.ListOfSalesTax[i].Text + "</option>");
                    }
                }

                $('#' + mainDiv + ' .lstDiscount').empty();
                $('#' + mainDiv + ' .lstDiscount').append("<option value>-- Select --</option>");
                if (response.Data.ListOfDiscountType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfDiscountType.length; i++) {
                        $('#' + mainDiv + ' .lstDiscount').append("<option value='" + response.Data.ListOfDiscountType[i].Value + "'>" + response.Data.ListOfDiscountType[i].Text + "</option>");
                    }
                }
            }
        });
    });

    $(document).on("blur", ".vendorName", function (e) {
        if ($(this).val() == '')
            return;
        var that = this;
        var fileName = $(this).siblings('.invoiceFileName').val();
        var vendorName = $(this).val();
        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { vendorName: vendorName, imagePath: fileName },
            url: '/Bills/GetVendorDetail',
            success: function (response) {

                var mainDiv = "div_" + $(that).siblings('.invoiceFileName').val();
                $('#' + mainDiv + ' #btnAddNewItem').attr("attr-vendorid", response.Data.VendorId);

                $('#' + mainDiv + ' .PaymentCycleId').empty();
                $('#' + mainDiv + ' .PaymentCycleId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPaymentCycle.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPaymentCycle.length; i++) {
                        $('#' + mainDiv + ' .PaymentCycleId').append("<option value='" + response.Data.ListOfPaymentCycle[i].Value + "'>" + response.Data.ListOfPaymentCycle[i].Text + "</option>");
                    }
                }

                $('#' + mainDiv + ' .PurchaseOrderId').empty();
                $('#' + mainDiv + ' .PurchaseOrderId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPurchaseNo.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPurchaseNo.length; i++) {
                        $('#' + mainDiv + ' .PurchaseOrderId').append("<option value='" + response.Data.ListOfPurchaseNo[i].Value + "'>" + response.Data.ListOfPurchaseNo[i].Text + "</option>");
                    }
                }

                $('#' + mainDiv + ' .lstSalesTax').empty();
                $('#' + mainDiv + ' .lstSalesTax').append("<option value>-- Select --</option>");
                if (response.Data.ListOfSalesTax.length > 0) {
                    for (var i = 0; i < response.Data.ListOfSalesTax.length; i++) {
                        $('#' + mainDiv + ' .lstSalesTax').append("<option value='" + response.Data.ListOfSalesTax[i].Value + "'>" + response.Data.ListOfSalesTax[i].Text + "</option>");
                    }
                }

                $('#' + mainDiv + ' .lstDiscount').empty();
                $('#' + mainDiv + ' .lstDiscount').append("<option value>-- Select --</option>");
                if (response.Data.ListOfDiscountType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfDiscountType.length; i++) {
                        $('#' + mainDiv + ' .lstDiscount').append("<option value='" + response.Data.ListOfDiscountType[i].Value + "'>" + response.Data.ListOfDiscountType[i].Text + "</option>");
                    }
                }
            }
        });
    });
});

function select2_search($el, term) {
    $el.select2('open');
    $("input.select2-search__field").eq(0).val(term).trigger("input");
    // Get the search box within the dropdown or the selection
    // Dropdown = single, Selection = multiple
    //var $search = $el.data('select2').dropdown.$search || $el.data('select2').selection.$search;
    //// This is undocumented and may change in the future

    //$search.val(term);
    //$search.trigger('input');
}

function GetItemDetail(that) {
    $(that).closest('tr').find('.UOMforCustomerAndVendor').val('');
    $(that).closest('tr').find('.unitPrice').val(0.00);
    $(that).closest('tr').find('.ttl').val(0.00);
    $(that).closest('tr').find('.taxPercentage').val(0.00);

    var itemCodeId = $(that).val();
    if (itemCodeId == undefined || itemCodeId == '') {
        return;
    }
    var selectedText = $(that).closest('tr').find(".ItemDescription :selected").text();
    $(that).closest('tr').find('.hdnItemCodeName').val(selectedText);
    var vendorId = $(that).closest('tr').find('.hdnVendorId').val();
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { vendorId: vendorId, itemCodeId: itemCodeId },
        url: '/PurchaseOrder/GetItemTaxRate',
        success: function (res) {
            $(that).closest('tr').find('.hdnTaxPercentage').val(parseFloat(res.Data.ItemTax).toFixed(3));
            $(that).closest('tr').find('.hdnItemCode').val(res.Data.ItemCodeName);
            $(that).closest('tr').find('.hdnItemCodeId').val(itemCodeId);

            /*TotalCalculation(that);*/
        },
        error: function (e) {
        }
    });
}

function GetItemRates(that) {
    var Id = $(that).val();
    var ItemCodeId = $(that).closest('tr').find('.ItemDescription').val();
    var vendorId = $(that).closest('tr').find('.hdnVendorId').val();
    var itemCodeId = $(that).val();
    if (Id == undefined || Id == '') {
        return;
    }
    var selectedText = $(that).closest('tr').find(".UOMforCustomerAndVendor :selected").text();
    $(that).closest('tr').find('.hdnUOMName').val(selectedText);
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { vendorId: vendorId, itemCodeId: ItemCodeId, unitOfMeasureId: Id },
        url: '/PurchaseOrder/GetItemRate',
        success: function (res) {
            $(that).closest('tr').find('.unitPrice').val(parseFloat(res.Data.UnitPrice).toFixed(2));
            $(that).closest('tr').find('.UnitPrice').val(parseFloat(res.Data.UnitPrice).toFixed(2));
            $(that).closest('tr').find('.hdnUOMforCustomerAndVendorId').val(Id);
            TotalCaluculation(that);
            /*TotalCalculation(that);*/
        },
        error: function (e) {
        }
    });
}

function TotalCaluculation(that) {

    var quantity = parseFloat($(that).closest('tr').find('.txtquantity').val());
    var unitPrice = parseFloat($(that).closest('tr').find('.unitPrice').val());
    var ttl = 0;
    if (quantity > 0 && unitPrice > 0) {
        ttl = (quantity * unitPrice);
        $(that).closest('tr').find('.ttl').val((ttl).toFixed(2));
        $(that).closest('tr').find('.hdnTotal').val((ttl).toFixed(2));
    }

    if (ttl > 0) {
        var tax = parseFloat($(that).closest('tr').find('.hdnTaxPercentage').val());
        var totalTax = (ttl * tax) / 100;
        $(that).closest('tr').find('.hdnTax').val((parseFloat(totalTax).toFixed(3)));
        $(that).closest('tr').find('.taxPercentage').val((parseFloat(totalTax).toFixed(3)));
    }

    var subTotal = 0;
    var tax = 0;
    $("#tblItems tbody tr").each(function () {
        if ($(this).find('.hdnTotal').val() != undefined) {
            subTotal += parseFloat($(this).find('.hdnTotal').val());
        }
        if ($(this).find('.hdnTax').val() != undefined) {
            tax += parseFloat($(this).find('.hdnTax').val());
        }
    });

    $("#lblSubTotal").text(subTotal.toFixed(2));
    $("#SubTotal").val(subTotal.toFixed(2));

    var salestax = parseFloat($('.SalesTaxPercentage').val());
    var subtotal = parseFloat($('#lblSubTotal').text());

    var salesTaxAmount = subtotal * salestax / 100;
    $('#hdnSalesTaxAmount').text('$ ' + salesTaxAmount.toFixed(2));
    $('.SalesTaxAmount').val(salesTaxAmount.toFixed(2));


    $("#lblTaxTotal").text(tax.toFixed(3));
    $("#TaxTotal").val(tax.toFixed(2));

    $("#lblTotal").text((subTotal + tax).toFixed(2));
    $("#Total").val((subTotal + tax).toFixed(2));

    CalculateDiscount();

}

function CalculateDiscount() {
    var salesAmount = parseFloat($('.SalesTaxAmount').val());
    var SubTotal = parseFloat($("#SubTotal").val());
    var Tax = parseFloat($("#TaxTotal").val());

    var ttl = salesAmount + SubTotal + Tax;
    $("#Total").val(ttl);
    $("#lblTotal").text("$ " + ttl.toFixed(2));



    var discountType = $("#DiscountType").val();
    var Discount = parseFloat($("#Discount").val());
    if (discountType == "0") {
        var disc = ((parseFloat($("#Total").val()) * Discount) / 100);
        $("#lblDiscount").text("$ -" + disc.toFixed(2));
        $("#lblGrandTotal").text("$ " + (parseFloat($("#Total").val()) - disc).toFixed(2));
        $("#GrandTotal").val((parseFloat($("#Total").val()) - disc));
        $("#TotalDiscount").val(disc);
    }
    else {
        $("#lblDiscount").text("$ -" + Discount.toFixed(2));
        $("#lblGrandTotal").text("$ " + (parseFloat($("#Total").val()) - Discount).toFixed(2));
        $("#GrandTotal").val((parseFloat($("#Total").val()) - Discount));
        $("#TotalDiscount").val(Discount);
    }
}

function GetInvoice(that) {
    $(".maillist li").removeClass("active");
    $(that).addClass("active");
    var file = $(that).find("#fileName").val();
    GetAllTextBounding(file);
    //if ($("#div_" + file + " .invoiceDetail").html() != '') {
    //    $(".MainDiv").addClass("d-none");
    //    $("#div_" + file + "").removeClass("d-none")
    //    return
    //}
    //var _url = '/Bills/GenerateInvoice';
    //$.ajax({
    //    url: _url,
    //    type: 'POST',
    //    data: { ImagePath: file },
    //    success: function (result) {
    //        $("#div_" + file + " .invoiceDetail").append(result);

    //        $(".form-control").droppable({
    //            tolerance: 'pointer'
    //        });

    //        $(".select2").droppable({
    //            tolerance: 'pointer'
    //        });

    //        $('.datetimepicker1').datetimepicker({
    //            useCurrent: false,
    //            format: 'MM/DD/YYYY'
    //        });
    //        $('.datetimepicker2').datetimepicker({
    //            useCurrent: false,
    //            format: 'MM/DD/YYYY'
    //        });

    //        GetAllTextBounding(file);

    //        $(".MainDiv").addClass("d-none");
    //        $("#div_" + file + "").removeClass("d-none")
    //    },
    //    error: function (jqXHR) {
    //    },
    //    complete: function (jqXHR, status) {
    //    }
    //});
}

function GetAllTextBounding(fileName) {
    if (fileName != undefined && fileName != '') {
        var _url = '/Bills/GetAllTextBoundings';
        $.ajax({
            url: _url,
            type: 'GET',
            data: { ImagePath: fileName },
            success: function (result) {
                $("#InvDetail").html('');
                $("#InvDetail").css("height", result.height);
                $("#InvDetail").css("width", result.width);

                if (result.data != undefined && result.data != null) {
                    if (result.data.length > 0) {
                        for (var i = 0; i < result.data.length; i++) {
                            var previousWord = null;

                            if (i > 0)
                                previousWord = result.data[i - 1];

                            generateLabeledWords(result.data[i], previousWord, i, fileName);
                        }

                        bindDraggable();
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

function bindDraggable() {
    $(".invoice-word").draggable({
        cursor: 'pointer',
        helper: 'clone',
        opacity: 0.01
    }).click(function () {
        $(this).toggleClass('span-selected');
    });
}   

function generateLabeledWords(currentWord, previousWord, index,file) {
    var previousWordLeft = 0.0;
    var previousWordTop = 0.0;
    var previousWordEnd = 0.0;

    var currentWordLeft = currentWord.X / 3.125;
    var currentWordTop = currentWord.Y / 3.125;

    var isSameLineWord = true;

    if (previousWord != null) {
        var previousWordSelector = "invoiceWord" + (index - 1);

        //previousWordLeft = previousWord.X / 3.125;
        previousWordLeft = $('#' + previousWordSelector).position().left;
        previousWordTop = previousWord.Y / 3.125;

        isSameLineWord = (currentWordTop - previousWordTop) > -5 && (currentWordTop - previousWordTop) < 5;

        if (isSameLineWord) {
            previousWordEnd = previousWordLeft + $('#' + previousWordSelector).width();

            if ((currentWordLeft - previousWordEnd) < 5) {
                currentWordLeft = previousWordEnd + 5;
            }
        }
    }

    var currentWordSpan = document.createElement('span');
    currentWordSpan.id = "invoiceWord" + index;
    currentWordSpan.className = "invoice-word";
    currentWordSpan.textContent = currentWord.Word + " ";
    currentWordSpan.style.position = 'absolute';
    currentWordSpan.style.left = currentWordLeft + 'px';
    currentWordSpan.style.top = currentWordTop + 'px';
    $("#InvDetail").append(currentWordSpan);
    //$("#InvDetail").append(currentWordSpan);
}

function CreateBill() {
    var file = $(".maillist li.active #fileName").val();
    window.location.href = "/Bills/CreateBill?fileName=" + file
}