$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function onGridDataBound(e) {
    var grid = e.sender;
    grid.refresh(); // Refresh the grid to ensure pagination is correctly displayed.
}

function ReadParamVendorPayment() {
    var SearchText = document.getElementById('SearchText1').value;
    var VendorId = $("#VendorId").val();
    var InvoiceId = $("#InvoiceId").val();
    return {
        SearchText: SearchText,
        VendorId: VendorId,
        invoiceId: InvoiceId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}


const storageKey = "VendorePaymentDetails";
function loadFromLocalStorage() {
    const storedData = JSON.parse(localStorage.getItem(storageKey)) || [];
    const grid = $("#InvoiceGrid").data("kendoGrid");
    storedData.forEach(item => {
        const row = grid.tbody.find(`tr[data-uid='${item.Uid}']`);
        if (row.length > 0) {
            const checkbox = row.find(".checkbox");
            const textbox = row.find(".k-textbox");
            if (item.AmountPaid) {
                checkbox.prop("checked", true);
                textbox.val(kendo.toString(item.AmountPaid, "n2"));
            } else {
                checkbox.prop("checked", false);
                textbox.val("");
            }
        }
    });
    updateTotalAmountPaid();
}
function updateLocalStorage(row, dataItem) {
    const amountPaid = parseFloat(row.find(".k-textbox").val().replace(/[^0-9.-]+/g, "")) || 0;
    let paymentData = JSON.parse(localStorage.getItem(storageKey)) || {};
    paymentData[dataItem.InvoiceId] = {
        InvoiceId: dataItem.InvoiceId,
        PaymentInfoId: dataItem.PaymentInfoId,
        OpenAmount: dataItem.OpenAmount,
        AmountPaid: amountPaid
    };
    localStorage.setItem(storageKey, JSON.stringify(paymentData));
}
// Save data to local storage
function saveToLocalStorage() {
    const grid = $("#InvoiceGrid").data("kendoGrid");
    const storedData = [];
    grid.tbody.find("tr").each(function () {
        const row = $(this);
        const dataItem = grid.dataItem(row);
        const checkbox = row.find(".checkbox").prop("checked");
        const amountPaidValue = parseFloat(row.find(".k-textbox").val().replace(/[^0-9.-]+/g, "")) || 0;

        storedData.push({
            Uid: dataItem.uid,
            InvoiceId: dataItem.InvoiceId,
            PaymentInfoId: dataItem.PaymentInfoId,
            OpenAmount: dataItem.OpenAmount,
            AmountPaid: checkbox ? amountPaidValue : 0
        });
    });
    localStorage.setItem(storageKey, JSON.stringify(storedData));
}

// Update total amount paid
function updateTotalAmountPaid() {
    let totalAmountPaid = 0;
    //const grid = $("#InvoiceGrid").data("kendoGrid");
    //grid.tbody.find(".k-textbox").each(function () {
    //    const value = parseFloat($(this).val().replace(/[^0-9.-]+/g, ""));
    //    if (!isNaN(value)) {
    //        totalAmountPaid += value;
    //    }
    //});
    var storedData = JSON.parse(localStorage.getItem(storageKey)) || [];
    for (let key in storedData) {
        if (storedData.hasOwnProperty(key)) {
            totalAmountPaid += storedData[key].AmountPaid || 0;
        }
    }
    $("#ReceivedAmount").text("$ " + totalAmountPaid.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }));
    $("#Amount").val(kendo.toString(totalAmountPaid, "n2"));
}
$(document).ready(function () {
    localStorage.removeItem(storageKey);
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(document).on("change", "#VendorId", function () {
        localStorage.removeItem(storageKey);
        var grid = $("#InvoiceGrid").data("kendoGrid");
        if (grid) {
            grid.dataSource.read();
        }
    });



    // Load data from local storage and pre-fill the grid


    // Handle checkbox change
    $(document).on("change", ".checkbox", function () {
        const row = $(this).closest("tr");
        const grid = $("#InvoiceGrid").data("kendoGrid");
        const dataItem = grid.dataItem(row);
        const amountPaidInput = row.find(".k-textbox");
        const openAmount = dataItem.OpenAmount;

        if ($(this).prop("checked")) {
            amountPaidInput.val(kendo.toString(openAmount, "n2"));
        } else {
            amountPaidInput.val("");
        }
        updateTotalAmountPaid();
        updateLocalStorage(row, dataItem);
        //saveToLocalStorage();
    });

    // Handle text input blur
    $(document).on("blur", ".k-textbox", function () {
        const row = $(this).closest("tr");
        const grid = $("#InvoiceGrid").data("kendoGrid");
        const dataItem = grid.dataItem(row);
        const openAmount = dataItem.OpenAmount;
        const amountPaidValue = parseFloat($(this).val().replace(/[^0-9.-]+/g, ""));

        if (amountPaidValue > openAmount) {
            $(this).val("");
            alert("Amount Paid cannot exceed Open Amount.");
            return;
        }

        const checkbox = row.find(".checkbox");
        if (amountPaidValue > 0) {
            checkbox.prop("checked", true);
        } else {
            checkbox.prop("checked", false);
        }
        updateLocalStorage(row, dataItem);
        updateTotalAmountPaid();
        /*saveToLocalStorage();*/
    });

    // Handle 'Check All' checkbox change
    $(document).on("change", ".checkAllJTList", function () {
        const checked = $(this).prop("checked");
        const grid = $("#InvoiceGrid").data("kendoGrid");

        grid.tbody.find(".checkbox").prop("checked", checked).each(function () {
            const row = $(this).closest("tr");
            const dataItem = grid.dataItem(row);
            const openAmount = dataItem.OpenAmount;
            const amountPaidInput = row.find(".k-textbox");

            if (checked) {
                amountPaidInput.val(kendo.toString(openAmount, "n2"));
            } else {
                amountPaidInput.val("");
            }
            updateLocalStorage(row, dataItem);
        });
        updateTotalAmountPaid();
        /*saveToLocalStorage();*/
    });

    $(document).on("submit", "#formVendorPayment", function (e) {
        VendorPaymentValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    e.preventDefault();
                    let paymentData = JSON.parse(localStorage.getItem(storageKey)) || {};
                    let i = 0;
                    for (let key in paymentData) {
                        let data = paymentData[key];
                        if (data.AmountPaid != undefined && data.AmountPaid != null && data.AmountPaid > 0) {
                            arr.push({ name: `VendorPayments[${i}].InvoiceId`, value: data.InvoiceId });
                            arr.push({ name: `VendorPayments[${i}].PaymentInfoId`, value: data.PaymentInfoId });
                            arr.push({ name: `VendorPayments[${i}].OpenAmount`, value: data.OpenAmount });
                            arr.push({ name: `VendorPayments[${i}].AmountPaid`, value: data.AmountPaid });
                            i++;
                        }
                    }
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    localStorage.removeItem(storageKey);
                    window.location.href = "/Bills/Index#parentHorizontalTab4";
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

    // Initialize grid with stored data
    loadFromLocalStorage();

    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr');
        }
    });

  
});

function DataBound(e) {
    //if (e.sender._data.length > 0) {
    //    $("#ttlCustomerBalance").text("$ " + e.sender._data[0].CustomerBalance.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }));
    //}
    //else {
    //    $("#ttlCustomerBalance").text("$ " + 0);
    //}
    var grid = $("#InvoiceGrid").data("kendoGrid");
    grid.pager.resize();
    var totalAmount = 0;
    grid.tbody.find(".checkbox:checked").each(function () {
        const row = $(this).closest("tr");
        const dataItem = grid.dataItem(row);
        const openAmount = dataItem.OpenAmount;
        row.find(".k-textbox").val(openAmount);
    });
    var storedData = JSON.parse(localStorage.getItem(storageKey)) || [];
    grid.tbody.find("tr").each(function () {
        const row = $(this);
        const dataItem = grid.dataItem(row);

        const storedRow = storedData[dataItem.InvoiceId];
        //const storedRow = storedData.find(item => item.InvoiceId === dataItem.InvoiceId); // Match by Uid

        if (storedRow) {
            // Restore checkbox and textbox values
            row.find(".checkbox").prop("checked", storedRow.AmountPaid > 0);
            row.find(".k-textbox").val(storedRow.AmountPaid > 0 ? storedRow.AmountPaid : "");

            // Update total amount
            //totalAmount += parseFloat(storedRow.AmountPaid) || 0;
        } else {
            if (row.find(".checkbox:checked")) {
                updateLocalStorage(row, dataItem);
            }
            // Clear checkbox and textbox if no stored data
            //row.find(".checkbox").prop("checked", false);
            //row.find(".k-textbox").val("");
        }
    });
    storedData = JSON.parse(localStorage.getItem(storageKey)) || [];
    for (let key in storedData) {
        if (storedData.hasOwnProperty(key)) {
            totalAmount += storedData[key].AmountPaid || 0;
        }
    }
    //totalAmount = storedData.reduce((sum, item) => sum + (parseFloat(item.AmountPaid) || 0), 0);
    /*$("#ReceivedAmount").text("$ " + totalAmount.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }));*/
    $("#Amount").val(totalAmount.toFixed(2));
}
function VendorPaymentValidation() {
    $("#formVendorPayment").validate({
        rules: {
            VendorId: { required: true },
            PaymentDate: { required: true },
            PaymentMethodId: { required: true }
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