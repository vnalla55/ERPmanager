$(document).ready(function () {

    $(".twofix").on('blur', function () {
        var currentObj = $(this);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    });


    $('#hdnJobTicketIds').select2({
        closeOnSelect: false
    });

    $("#btnProjectGeberateInvoice").click(function () {
        var remainigAmount = $('#RemainigAmount').val()
        var ProjectId = $('#ProjectId').val()
        var idArr = [];
        var JobTicketIdArr = [];
        var grid = $("#BidTicketsBilledOut").data("kendoGrid");
        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
            JobTicketIdArr.push(dataItem.JobTicketId);
        });
        var _url = '/ProjectInvoice/AddInvoice';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to Generate Invoice?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    data: { remainigAmount: remainigAmount, JobTicketIdArr: JobTicketIdArr, ProjectId: ProjectId },
                    success: function (result) {
                        $("#AddProjectInvoice").modal('show');
                        $("#AddProjectInvoice .modal-body").html(result);
                    },
                    error: function () {
                    }
                });
            }
        }
        else {
            toastr.info("Please select at least one Job Ticket.", "Validation");
        }
    });

});
$(document).on("click", "#btnCancel", function (e) {
    $("#AddProjectInvoice").modal('hide');
});

$('.datetimepickerInvoiceDate').datetimepicker({
    useCurrent: false,
    format: 'MM/DD/YYYY'
});
$('.datetimepickerDueDate').datetimepicker({
    useCurrent: false,
    format: 'MM/DD/YYYY'
});


$(document).on("change", "#PercentageOfProject", function (e) {
    var RemainingTotal = parseFloat($('#RemainigAmount').val());
    var PercentageOfProject = parseFloat($('#PercentageOfProject').val());
    if (RemainingTotal != null && RemainingTotal != undefined) {
        var ProjectAmount = (RemainingTotal * PercentageOfProject) / 100;
        $('#PercetageAmount').val(parseFloat(ProjectAmount).toFixed(2));
    }
});

$(document).on("change", "#IsRemainingTotal,#IsPercentageOfProject,#IsCustomAmount", function (e) {
    if ($("#IsRemainingTotal").prop("checked")) {
        $("#PercentageOfProject").prop("readonly", true);
        $("#CustomAmount").prop("readonly", true);
        var amount = parseFloat($('#RemainingTotal').val());
        $('#ProjectAmounts').val(amount);
    }
    if ($("#IsPercentageOfProject").prop("checked")) {
        $("#CustomAmount").prop("readonly", true);
        $("#PercentageOfProject").removeAttr('readonly');
        var amount = parseFloat($('#PercetageAmount').val());
        $('#ProjectAmounts').val(amount);
    }
    if ($("#IsCustomAmount").prop("checked")) {
        $("#PercentageOfProject").prop("readonly", true);
        $("#CustomAmount").removeAttr('readonly');
        var amount = parseFloat($('#CustomAmount').val());
        $('#ProjectAmounts').val(amount);
    }
});

$(document).on("blur", "#PercentageOfProject,#CustomAmount", function (e) {
    if ($("#IsRemainingTotal").prop("checked")) {
        $("#PercentageOfProject").prop("readonly", true);
        $("#CustomAmount").prop("readonly", true);
        var amount = parseFloat($('#RemainingTotal').val());
        $('#ProjectAmounts').val(amount);
    }
    if ($("#IsPercentageOfProject").prop("checked")) {
        $("#CustomAmount").prop("readonly", true);
        $("#PercentageOfProject").removeAttr('readonly');
        var amount = parseFloat($('#PercetageAmount').val());
        $('#ProjectAmounts').val(amount);
    }
    if ($("#IsCustomAmount").prop("checked")) {
        $("#PercentageOfProject").prop("readonly", true);
        $("#CustomAmount").removeAttr('readonly');
        var amount = parseFloat($('#CustomAmount').val());
        $('#ProjectAmounts').val(amount);
    }
});


$(document).on("click", "#ProjectInvoiceSave", function (e) {
    if ($("#IsRemainingTotal").prop("checked")) {
        var amount = parseFloat($('#RemainingTotal').val());
        if (amount <= 0 || isNaN(amount)) {
            toastr.info("Please Enter Project Amount", "Validation");
            e.preventDefault();
            return false;
        }
        //$('#ProjectAmount').val(amount);
    }
    if ($("#IsPercentageOfProject").prop("checked")) {
        var amount = parseFloat($('#PercetageAmount').val());
        if (amount <= 0 || isNaN(amount)) {
            toastr.info("Please Enter Project Amount", "Validation");
            e.preventDefault();
            return false;
        }
        //$('#ProjectAmount').val(amount);
    }
    if ($("#IsCustomAmount").prop("checked")) {
        var amount = parseFloat($('#CustomAmount').val());
        if (amount <= 0 || isNaN(amount)) {
            toastr.info("Please Enter Project Amount", "Validation");
            e.preventDefault();
            return false;
        }
        //$('#ProjectAmount').val(amount);
    }
    $("#divLoading").show();
});


$(document).on("blur", "#DiscountValue", function (e) {
    CalculateDiscount();
});

$(document).on("change", "#DiscountType", function (e) {
    CalculateDiscount();
});

function CalculateDiscount() {
    var SubTotal = parseFloat($("#SubTotal").val());
    var Tax = parseFloat($("#Tax").val());

    var ttl = SubTotal + Tax;
    $("#Total").val(ttl);
    $("#lblTotal").text("$ " + ttl.toFixed(2));

    var discountType = $("#DiscountType").val();
    var Discount = parseFloat($("#DiscountValue").val());

    Discount = isNaN(Discount) ? 0 : Discount;

    if (discountType == "0") {
        var disc = ((parseFloat($("#Total").val()) * Discount) / 100);
        $("#lblDiscount").text("$ -" + disc.toFixed(2));
        $(".hdnlblDiscount").val(disc.toFixed(2));
        $("#lblGrandTotal").text("$ " + (parseFloat($("#Total").val()) - disc).toFixed(2));
        $("#GrandTotal").val((parseFloat($("#Total").val()) - disc));
        $("#TotalDiscount").val(disc);
    }
    else {
        $("#lblDiscount").text("$ -" + Discount.toFixed(2));
        $(".hdnlblDiscount").val(Discount.toFixed(2));
        $("#lblGrandTotal").text("$ " + (parseFloat($("#Total").val()) - Discount).toFixed(2));
        $("#GrandTotal").val((parseFloat($("#Total").val()) - Discount));
        $("#TotalDiscount").val(Discount);
    }
}

$(document).on("change", "#TermId", function (e) {
    var selectedText = $("#TermId").find(":selected").text();
    var regex = /\d+/;
    var paymentTerms = selectedText.match(regex)

    var InvoiceDate = $("#InvoiceDate").val();

    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { invoiceDate: InvoiceDate, Term: paymentTerms },
        url: '/ProjectInvoice/GetInvoiceDueDate',
        success: function (res) {
            var ServiceStartDate = new Date(res.data)
            var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
            $("#DueDate").val(ServiceDate);
        }
    });
});


$(document).on("submit", "#formProjectInvoiceSave", function (e) {
    ProjectInvoiceValidation();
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
                window.location.href = "/project/bidticketsbilledout?projectId=" + res.Data + "#parentHorizontalTab2";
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

function ProjectInvoiceValidation() {
    $("#formProjectInvoiceSave").validate({
        rules: {
            CustomerName: { required: true },
            CustomerEmail: { required: true, email: true },
            InvoiceNo: { required: true },
            JobTicketIds: { required: true },
            InvoiceDate: { required: true },
            DueDate: { required: true },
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

    //jQuery.validator.addClassRules('ItemId', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('ItemDescription', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('UOMId', {
    //    required: true
    //});
}

//Due Calculation Old Code
//function DueCalculation(that) {
//    var RemainingTotal = parseFloat($('.ProjectAmounts').val());
//    var AmountEntered = parseFloat($(that).closest("tr").find(".AmountEntered").val());
//    if (isNaN(AmountEntered)) {
//        AmountEntered = 0.00;
//    }

//    var hdnAmountEntered = parseFloat($(that).closest("tr").find(".hdnAmountEntered").val());

//    if (AmountEntered > (RemainingTotal + hdnAmountEntered)) {
//        toastr.info("Please Enter less than Remaining Amount", "Validation");
//        $(that).closest("tr").find(".AmountEntered").val(0.00);

//        $('.ProjectAmounts').val(RemainingTotal + hdnAmountEntered);
//        $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(0.00).toFixed(2))
//        $(that).closest("tr").find(".hdnAmountEntered").val(0.00);
//        return false;
//    }
//    var amount = (RemainingTotal + hdnAmountEntered) - AmountEntered;
//    $(that).closest("tr").find(".hdnAmountEntered").val(AmountEntered);
//    $('.ProjectAmounts').val(parseFloat(amount).toFixed(2));

//    var Total = parseFloat($(that).closest("tr").find(".Total").val());
//    var AmountOfTotal = Total - AmountEntered;
//    $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(AmountOfTotal).toFixed(2))
//}

//Due Calculation Old Code after new Line Add
//function DueCalculation(that) {
//    var type = $(that).closest("tr").find(".AmountOrPercentage").val();

//    if (type == "1" || type == undefined) {
//        var RemainingTotal = parseFloat($('.ProjectAmounts').val());
//        var AmountEntered = parseFloat($(that).closest("tr").find(".AmountEntered").val());
//        if (isNaN(AmountEntered)) {
//            AmountEntered = 0.00;
//        }

//        var hdnAmountEntered = parseFloat($(that).closest("tr").find(".hdnAmountEntered").val());

//        if (AmountEntered > (RemainingTotal + hdnAmountEntered)) {
//            toastr.info("Please Enter less than Remaining Amount", "Validation");
//            $(that).closest("tr").find(".AmountEntered").val(0.00);

//            $('.ProjectAmounts').val(RemainingTotal + hdnAmountEntered);
//            $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(0.00).toFixed(2))
//            $(that).closest("tr").find(".hdnAmountEntered").val(0.00);
//            return false;
//        }
//        var amount = (RemainingTotal + hdnAmountEntered) - AmountEntered;
//        $(that).closest("tr").find(".hdnAmountEntered").val(AmountEntered);
//        $('.ProjectAmounts').val(parseFloat(amount).toFixed(2));

//        var Total = parseFloat($(that).closest("tr").find(".Total").val());
//        var AmountOfTotal = Total - AmountEntered;
//        $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(AmountOfTotal).toFixed(2))
//    }
//    else {

//        var RemainingTotal = parseFloat($('.ProjectAmounts').val());
//        var AmountEntered = parseFloat($(that).closest("tr").find(".AmountEntered").val());
//        var totalProjectAmount = $('#ProjectInvoiceAmount').val();;
//        AmountEntered = parseFloat((AmountEntered * totalProjectAmount) / 100);

//        if (isNaN(AmountEntered)) {
//            AmountEntered = 0.00;
//        }

//        var hdnAmountEntered = parseFloat($(that).closest("tr").find(".hdnAmountEntered").val());

//        if (AmountEntered > (RemainingTotal + hdnAmountEntered)) {
//            toastr.info("Please Enter less than Remaining Amount", "Validation");
//            $(that).closest("tr").find(".AmountEntered").val(0.00);

//            $('.ProjectAmounts').val(RemainingTotal + hdnAmountEntered);
//            $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(0.00).toFixed(2))
//            $(that).closest("tr").find(".hdnAmountEntered").val(0.00);
//            return false;
//        }
//        var amount = (RemainingTotal + hdnAmountEntered) - AmountEntered;
//        $(that).closest("tr").find(".hdnAmountEntered").val(AmountEntered);
//        $('.ProjectAmounts').val(parseFloat(amount).toFixed(2));

//        var Total = parseFloat($(that).closest("tr").find(".Total").val());
//        var AmountOfTotal = Total - AmountEntered;
//        $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(AmountOfTotal).toFixed(2))
//    }
//}

function DueCalculation(that) {
    var type = $(that).closest("tr").find(".AmountOrPercentage").val();

    if (type == undefined || type == "1") {
        var RemainingTotal = parseFloat($('.ProjectAmounts').val());
        var AmountEntered = parseFloat($(that).closest("tr").find(".AmountEntered").val());
        if (isNaN(AmountEntered)) {
            AmountEntered = 0.00;
        }
        var hdnAmountEntered = parseFloat($(that).closest("tr").find(".hdnAmountEntered").val());

        if (AmountEntered > (RemainingTotal + hdnAmountEntered)) {
            toastr.info("Please Enter less than Remaining Amount", "Validation");
            $('.ProjectAmounts').val(RemainingTotal + hdnAmountEntered);
            $(that).closest("tr").find(".AmountEntered").val(0.00);
            $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(0.00).toFixed(2))
            $(that).closest("tr").find(".hdnAmountEntered").val(0.00);
            $(that).closest("tr").find(".TotalText").text(parseFloat(0.00).toFixed(2));
            $(that).closest("tr").find(".Total").val(0.00);
            $(that).closest('tr').next('tr').find('.afterOfDueString').text('of ' + 0.00)
            CalculateSubTotalAndTotal();
            return false;
        }
        var amount = (RemainingTotal + hdnAmountEntered) - AmountEntered;
        $(that).closest("tr").find(".hdnAmountEntered").val(AmountEntered);
        $('.ProjectAmounts').val(parseFloat(amount).toFixed(2));

        var Total = parseFloat($(that).closest("tr").find(".Total").val());
        var AmountOfTotal = Total - AmountEntered;
        $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(AmountOfTotal).toFixed(2))

        //Calculate Total
        var qty = parseFloat($(that).closest("tr").find(".Qty").val());
        var setTotalValue = qty * AmountEntered;
        $(that).closest("tr").find(".TotalText").text(setTotalValue.toFixed(2));
        $(that).closest("tr").find(".Total").val(setTotalValue.toFixed(2));

        var index = $(that).closest('tr').find('#RowIndex').text()
        //Calculate Due String
        var projectAmount = parseFloat($('.ProjectAmounts').val());
        $('#tblItems > tbody  > tr').each(function () {
            var rowindex = $(this).closest('tr').find('#RowIndex').text()
            if (index != rowindex) {
                var amountEntered = parseFloat($(this).closest("tr").find(".AmountEntered").val());
                if (amountEntered == undefined || amountEntered != 0) {

                }
                else {
                    $(this).closest('tr').find('.afterOfDueString').text('of ' + projectAmount.toFixed(2));
                    $(this).closest('tr').find('.InvoiceTotalAmount').val(projectAmount.toFixed(2));
                }
            }
        });
        CalculateSubTotalAndTotal();
    }
    else {

        var RemainingTotal = parseFloat($('.ProjectAmounts').val());
        var AmountEntered = parseFloat($(that).closest("tr").find(".AmountEntered").val());
        var totalProjectAmount = $('#ProjectInvoiceAmount').val();;
        AmountEntered = parseFloat((AmountEntered * totalProjectAmount) / 100);

        if (isNaN(AmountEntered)) {
            AmountEntered = 0.00;
        }

        var hdnAmountEntered = parseFloat($(that).closest("tr").find(".hdnAmountEntered").val());

        if (AmountEntered > (RemainingTotal + hdnAmountEntered)) {
            toastr.info("Please Enter less than Remaining Amount", "Validation");
            $(that).closest("tr").find(".AmountEntered").val(0.00);

            $('.ProjectAmounts').val(RemainingTotal + hdnAmountEntered);
            $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(0.00).toFixed(2))
            $(that).closest("tr").find(".hdnAmountEntered").val(0.00);
            return false;
        }
        var amount = (RemainingTotal + hdnAmountEntered) - AmountEntered;
        $(that).closest("tr").find(".hdnAmountEntered").val(AmountEntered);
        $('.ProjectAmounts').val(parseFloat(amount).toFixed(2));

        var Total = parseFloat($(that).closest("tr").find(".Total").val());
        var AmountOfTotal = Total - AmountEntered;
        $(that).closest("tr").find('.AmountOfTotal').text(parseFloat(AmountOfTotal).toFixed(2))

        //Calculate Total
        var qty = parseFloat($(that).closest("tr").find(".Qty").val());
        var setTotalValue = qty * AmountEntered;
        $(that).closest("tr").find(".TotalText").text(setTotalValue.toFixed(2));
        $(that).closest("tr").find(".Total").val(setTotalValue.toFixed(2));

       
        //Calculate Due String
        var index = $(that).closest('tr').find('#RowIndex').text()
        var projectAmount = parseFloat($('.ProjectAmounts').val());
        $('#tblItems > tbody  > tr').each(function () {
            var rowindex = $(this).closest('tr').find('#RowIndex').text()
            if (index != rowindex) {
                var amountEntered = parseFloat($(this).closest("tr").find(".AmountEntered").val());
                if (amountEntered == undefined || amountEntered != 0) {

                }
                else {
                    $(this).closest('tr').find('.afterOfDueString').text('of ' + projectAmount.toFixed(2));
                    $(this).closest('tr').find('.InvoiceTotalAmount').val(projectAmount.toFixed(2));
                }
            }
        });

        CalculateSubTotalAndTotal();
    }
}


function InvoiceRemoveRow(that) {
    var RemainingTotal = parseFloat($('.ProjectAmounts').val());
    var hdnAmountEntered = parseFloat($(that).closest("tr").find(".hdnAmountEntered").val());
    var amount = RemainingTotal + hdnAmountEntered;
    $('.ProjectAmounts').val(parseFloat(amount).toFixed(2));

    var SubTotal = parseFloat($('#SubTotal').val());
    var Tax = parseFloat($('#Tax').val());

    var rowTotal = $(that).closest("tr").find(".Total").val();
    var rowtax = $(that).closest("tr").find(".TaxAmount").val();

    var finalSubTotal = SubTotal - rowTotal;
    var finalTax = Tax - rowtax;
    var finalTotal = finalSubTotal + finalTax;

    $('#SubTotal').val(finalSubTotal.toFixed(2));
    $('#Tax').val(finalTax.toFixed(3));
    $('#Total').val(finalTotal.toFixed(2));

    $('#lblSubTotal').text(finalSubTotal.toFixed(2));
    $('#lblTaxTotal').text(finalTax.toFixed(3));
    $('#lblTotal').text(finalTotal.toFixed(2));
   
    //Calculate Due String
    var index = $(that).closest('tr').find('#RowIndex').text()
    var projectAmount = parseFloat($('.ProjectAmounts').val());
    $('#tblItems > tbody  > tr').each(function () {
        var rowindex = $(this).closest('tr').find('#RowIndex').text()
        if (index != rowindex) {
            var amountEntered = parseFloat($(this).closest("tr").find(".AmountEntered").val());
            if (amountEntered == undefined || amountEntered != 0) {

            }
            else {
                $(this).closest('tr').find('.afterOfDueString').text('of ' + projectAmount.toFixed(2));
                $(this).closest('tr').find('.InvoiceTotalAmount').val(projectAmount.toFixed(2));
            }
        }
    });

    CalculateDiscount();

    $(that).closest('tr').remove();
};


$(document).on("click", "#btnAddInvoiceDetail", function (e) {
    var projectId = $("#ProjectId").val();
    var jobTicketIds = $(".hdnJobTicketIds").val();
    //var projectInvoiceAmount = $('#ProjectInvoiceAmount').val();
    var projectInvoiceAmount = $('.ProjectAmounts').val();
    var index = $('#tblItems tbody tr').length;
    var _url = '/ProjectInvoice/AddInvoiceDetail';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { projectId: projectId, jobTicketIds: jobTicketIds, projectInvoiceAmount: projectInvoiceAmount, index: index },
        success: function (result) {
            $('#tblItems').append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});


function Calculation(that) {
    var SubTotal = parseFloat($('#SubTotal').val());
    var Tax = parseFloat($('#Tax').val());

    var rowTotal = $(that).closest("tr").find(".Total").val();
    var rowtax = $(that).closest("tr").find(".TaxAmount").val();

    var finalSubTotal = SubTotal + rowTotal;
    var finalTax = Tax + rowtax;
    var finalTotal = finalSubTotal + finalTax;

    $('#SubTotal').val(finalSubTotal.toFixed(2));
    $('#Tax').val(finalTax.toFixed(3));
    $('#Total').val(finalTotal.toFixed(2));

    $('#lblSubTotal').text(finalSubTotal.toFixed(2));
    $('#lblTaxTotal').text(finalTax.toFixed(3));
    $('#lblTotal').text(finalTotal.toFixed(2));
    CalculateDiscount();
}

function GetPriceAndTax(that) {
    var projectId = $("#ProjectId").val();
    var bidClassOrItemId = $(that).val();
    var noOfJobticketCount = $(".hdnJobTicketIds option").length;
    var _url = '/ProjectInvoice/GetPriceAndTax';
    $.ajax({
        url: _url,
        type: 'Get',
        data: { projectId: projectId, bidClassOrItemId: bidClassOrItemId, noOfJobticketCount: noOfJobticketCount },
        success: function (res) {
            if (res.Code == 200 && res.Data != undefined && res.Data != null) {
                $(that).closest("tr").find('.bidItemOrClassPrice').text(res.Data.Price.toFixed(2));
                $(that).closest("tr").find('.bidItemOrClassTotal').text(res.Data.Total.toFixed(2));
                $(that).closest("tr").find('.bidItemOrClassTax').text(res.Data.TaxAmount.toFixed(3));

                $(that).closest("tr").find('.Price').val(res.Data.Price.toFixed(2));
                $(that).closest("tr").find('.Total').val(res.Data.Price.toFixed(2));
                $(that).closest("tr").find('.TaxAmount').val(res.Data.TaxAmount.toFixed(3));

                var rowTotal = parseFloat(res.Data.Total.toFixed(2));
                var subTotal = parseFloat($('#SubTotal').val());
                var rowTaxAmount = parseFloat(res.Data.TaxAmount.toFixed(3))
                var tax = parseFloat($('#Tax').val());

                var finalSubTotal = subTotal + rowTotal;
                var finalTax = tax + rowTaxAmount;
                var finalTotal = finalSubTotal + finalTax;

                $('#SubTotal').val(finalSubTotal.toFixed(2));
                //$('#Tax').val(finalTax.toFixed(3));
                $('#Total').val(finalTotal.toFixed(2));

                $('#lblSubTotal').text(finalSubTotal.toFixed(2));
                //$('#lblTaxTotal').text(finalTax.toFixed(3));
                $('#lblTotal').text(finalTotal.toFixed(2));
                CalculateDiscount();
            }
            else {
                $(that).closest("tr").find('.bidItemOrClassPrice').text(0);
                $(that).closest("tr").find('.bidItemOrClassTotal').text(0);
                $(that).closest("tr").find('.bidItemOrClassTax').text(0);
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}


function CalculateSubTotalAndTotal() {
    var subTotal = 0;
    $('#tblItems > tbody  > tr').each(function () {
        subTotal += parseFloat($(this).closest('tr').find('.Total').val());
    });
    $('#SubTotal').val(subTotal.toFixed(2));
    $('#lblSubTotal').text(subTotal.toFixed(2));

    var tax = parseFloat($('#Tax').val());
    var totalValue = subTotal + tax;
    $('#Total').val(totalValue.toFixed(2));
    $('#lblTotal').text(totalValue.toFixed(2));
    CalculateDiscount();
}

function AddTaxToTotalTax(that) {
    var tax = parseFloat($(that).closest('tr').find('.TaxAmount').val());
    var taxtotal = parseFloat($("#Tax").val());
    var finalTax = 0.000;
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
        $(that).closest('tr').find(".hdnIsTaxApply").val(true);
        finalTax = taxtotal + tax;

    } else {
        $(that).closest('tr').find(".hdnIsTaxApply").val(false);
        finalTax = taxtotal - tax;
    }
    $("#lblTaxTotal").text(finalTax.toFixed(3));
    $("#Tax").val(finalTax.toFixed(3));

    var tax = parseFloat($('#Tax').val());
    var subTotal = parseFloat($('#SubTotal').val())
    var totalValue = subTotal + tax;
    $('#Total').val(totalValue.toFixed(2));
    $('#lblTotal').text(totalValue.toFixed(2));
    CalculateDiscount();
}

