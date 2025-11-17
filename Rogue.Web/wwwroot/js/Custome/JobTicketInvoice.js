function autoResize(textarea) {
    textarea.style.height = 'auto'; // Reset height
    textarea.style.height = textarea.scrollHeight + 'px'; // Set to scroll height
}

function expandOnFocus(textarea) {
    autoResize(textarea); // Auto expand immediately on focus
}
$(document).ready(function () {


    $('.auto-resize').each(function () {
        autoResize(this);
    });

    $('.datetimepickerInvoiceDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });
    $('.datetimepickerDueDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });

    $('.serviceDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });


});

function InvoiceStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/JobTicket/InvoiceStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function openInNewTab(url) {
    // Open the file URL in a new tab
    window.open(url, '_blank');
}
$(document).on("focus", ".ItemIdSelect2", function (e) {
    //$('.ItemIdSelect2').each(function () {
    //    if ($(this).data("select2")) {
    //        $(this).select2("close");
    //    }
    //});

    //if ($this.data("select2")) {
    //    $this.select2('destroy').empty();
    //}

    var $this = $(this);
    var ddlContainer = $(this).closest('#dropdown-container');
    //closeAllSelect2Dropdowns();
    // Check if Select2 is already initialized
    if (!$this.data("select2")) {

        $(this).select2({
            placeholder: "-- Select --",
            ajax: {
                url: '/JobTicket/GetItems',
                dataType: 'json',
                delay: 250,
                data: function (params) {
                    return {
                        searchTerm: params.term,
                        page: params.page || 1
                    };
                },
                processResults: function (data) {
                    return {
                        results: data.results,
                        pagination: {
                            more: data.pagination.more
                        }
                    };
                }
            },
            minimumInputLength: 0,
            width: 'resolve',
            //dropdownParent: $('#dropdown-container'),
            dropdownParent: ddlContainer != undefined ? ddlContainer : $('#dropdown-container'),
            templateResult: function (item) {
                // Customize how results appear in the dropdown
                if (!item.id) {
                    return item.text; // For the placeholder
                }
                const category = item.category ? item.category : ''; // Show blank if category is null
                const bundle = item.isbundle;
                return $(
                    `<div style="display: flex; justify-content: space-between;">
                                <input type="hidden" value="${item.itemclassid}" class="itemClassId">
                                <span data-bundle="${bundle}">${item.text}</span>
                                <small class="text-muted">${category}</small>
                            </div>`
                );
            },
            templateSelection: function (item) {
                // Customize how selected item appears
                if (!item.id) {
                    return item.text; // For the placeholder
                }
                const category = item.category ? ` (${item.category})` : '';
                return `${item.text}${category}`;
            }
        });

        $this.select2("open");

    }
});

//$(document).on("focus", ".ItemIdSelect2", function (e) {
//    $('.ItemIdSelect2').each(function () {
//        if ($(this).data("select2")) {
//            $(this).select2("close");
//        }
//    });

//    //if ($this.data("select2")) {
//    //    $this.select2('destroy').empty();
//    //}

//    var $this = $(this);

//    closeAllSelect2Dropdowns();
//    // Check if Select2 is already initialized
//    if (!$this.data("select2")) {

//        $(this).select2({
//            placeholder: "-- Select --",
//            ajax: {
//                url: '/JobTicket/GetItems',
//                dataType: 'json',
//                delay: 250,
//                data: function (params) {
//                    return {
//                        searchTerm: params.term,
//                        page: params.page || 1
//                    };
//                },
//                processResults: function (data) {
//                    return {
//                        results: data.results,
//                        pagination: {
//                            more: data.pagination.more
//                        }
//                    };
//                }
//            },
//            minimumInputLength: 0,
//            width: 'resolve',
//            dropdownParent: $('#dropdown-container'),
//            templateResult: function (item) {
//                // Customize how results appear in the dropdown
//                if (!item.id) {
//                    return item.text; // For the placeholder
//                }
//                const category = item.category ? item.category : ''; // Show blank if category is null
//                const bundle = item.isbundle;
//                return $(
//                    `<div style="display: flex; justify-content: space-between;">
//                                <span data-bundle="${bundle}">${item.text}</span>
//                                <small class="text-muted">${category}</small>
//                            </div>`
//                );
//            },
//            templateSelection: function (item) {
//                // Customize how selected item appears
//                if (!item.id) {
//                    return item.text; // For the placeholder
//                }
//                const category = item.category ? ` (${item.category})` : '';
//                return `${item.text}${category}`;
//            }
//        });

//        $this.select2("open");

//    }
//});

function SetItemIdValue(that) {
    var glCodeId = $(that).val();
    var selectedText = $(that).find(':selected').text();
    var itemClassId = $(".select2-results__option--highlighted div .itemClassId").val();
    $(that).closest('tr').find(".ItemClassId").val(itemClassId);
    $(that).closest('tr').find(".ItemCodeId").val(glCodeId);
    $(that).closest('tr').find(".ItemName").val(selectedText);

    var _url = '/JobTicket/AddBundleItemJTInvoiceDetail';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { itemid: glCodeId },
        success: function (result) {
            if (result.Data != null && result.Data.length > 0) {
                setTimeout(function () {
                    for (var i = 0; i < result.Data.length; i++) {
                        AddNewItemInJTInvoice(result.Data[i].ItemCodeId, result.Data[i].BundleId, $(that).find('option:selected').text(), true, that);
                    }
                }, 500);
                $(that).closest('tr').find('.ItemDescription').val(result.Message);
                $(that).closest('tr').find('.IsBundle').val(true);
                $(that).closest('tr').find('.Quantity').val(1);
                $(that).closest('tr').find('.bqty').val(1);
                $(that).closest('tr').find('.Quantity').attr('readonly', true);
                $(that).closest('tr').find('.UnitPrice').attr('readonly', true);
                $(that).closest('tr').find('.Total').attr('readonly', true);
                $(that).closest('tr').find('.UOMId').attr('readonly', true);
                $(that).closest('tr[data-bundle-name]').attr('data-bundle-name', $(that).find('option:selected').text().replace(/\s+/g, ""));
                $(that).closest('tr').find('.UnitPrice').addClass('BRateAmt');
                $(that).closest('tr').find('.Total').addClass('BRateAmt');

            } else {
                $(that).closest('tr').find('.IsBundle').val(false);
                $(that).closest('tr').find('.Quantity').val(0);
                $(that).closest('tr').find('.bqty').val(0);
                $(that).closest('tr').find('.Quantity').attr('readonly', false);
                $(that).closest('tr').find('.UnitPrice').attr('readonly', false);
                $(that).closest('tr').find('.Total').attr('readonly', false);
                $(that).closest('tr').find('.UOMId').attr('readonly', false);
                $(that).closest('tr[data-bundle-name]').attr('data-bundle-name', '');
                $(that).closest('tr').find('.UnitPrice').removeClass('BRateAmt');
                $(that).closest('tr').find('.Total').removeClass('BRateAmt');
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });

}

let currentLabelId = '';
let currentHiddenInputId = '';

function openLabelEditModal(labelId, hiddenInputId) {
    currentLabelId = labelId;
    currentHiddenInputId = hiddenInputId;

    // Get current label text and set it in the modal input
    const currentText = document.getElementById(labelId).innerText;
    document.getElementById('editLabelTextBox').value = currentText;

    // Open modal
    $('#editLabelModal').modal('show');
}

function updateLabel() {
    // Get updated text from the modal input
    const updatedText = document.getElementById('editLabelTextBox').value;

    // Update the label text
    document.getElementById(currentLabelId).innerText = updatedText;

    // Update the hidden input value
    document.getElementById(currentHiddenInputId).value = updatedText;

    // Close modal
    $('#editLabelModal').modal('hide');
}

//$('.ItemIdSelect2').select2({
//    placeholder: "-- Select --",
//    ajax: {
//        url: '/JobTicket/GetItems',
//        dataType: 'json',
//        delay: 250,
//        data: function (params) {
//            return {
//                searchTerm: params.term,
//                page: params.page || 1
//            };
//        },
//        processResults: function (data) {
//            return {
//                results: data.results,
//                pagination: {
//                    more: data.pagination.more
//                }
//            };
//        }
//    },
//    minimumInputLength: 0,
//    width: 'resolve'
//});

$('.ItemIdSelect2').select2({
    placeholder: "-- Select --",
    ajax: {
        url: '/JobTicket/GetItems',
        dataType: 'json',
        delay: 250,
        data: function (params) {
            return {
                searchTerm: params.term,
                page: params.page || 1
            };
        },
        processResults: function (data) {
            return {
                results: data.results,
                pagination: {
                    more: data.pagination.more
                }
            };
        }
    },
    minimumInputLength: 0,
    width: 'resolve',
    dropdownParent: $('#dropdown-container'),
    templateResult: function (item) {
        // Customize how results appear in the dropdown
        if (!item.id) {
            return item.text; // For the placeholder
        }
        const category = item.category ? item.category : ''; // Show blank if category is null
        return $(
            `<div style="display: flex; justify-content: space-between;">
                 <input type="hidden" value="${item.itemclassid}" class="itemClassId">
                <span data-bundle="${item.isbundle}">${item.text}</span>
                <small class="text-muted">${category}</small>
            </div>`
        );
    },
    templateSelection: function (item) {
        // Customize how selected item appears
        if (!item.id) {
            return item.text; // For the placeholder
        }
        const category = item.category ? ` (${item.category})` : '';
        return `${item.text}${category}`;
    }
});

function SendInvoiceLink(id) {
    var _url = '/CustomerInvoice/GetSendInvoiceLink';
    if (id != null && id != undefined) {
        $.ajax({
            url: _url,
            type: 'POST',
            data: { invoiceId: id },
            success: function (res) {
                if (res.Data != null && res.Data != undefined) {
                    $("#invoiceLinkModal").modal("show");
                    $("#invoiceLinkModal #InvoiceLink").val(res.Data);
                    $("#invoiceLinkModal #InvoiceId").val(id);
                }
            },
            error: function () {
            }
        });
    }
}
function copyLink() {
    const input = $("#InvoiceLink")[0];
    input.select();
    input.setSelectionRange(0, 99999);
    navigator.clipboard.writeText(input.value);
}

function DownloadPoFile(id) {
    location.href = '/JobTicket/DownloadInvoiceDocument?documentId=' + id
}

function deleteJobTicketInvoice(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/JobTicket/DeleteJobTicketInvoice?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#InvoiceTrackerGrid').data('kendoGrid').dataSource.read();
                    $('#ApprovedJobTicketGrid').data('kendoGrid').dataSource.read();
                    $('#JobTicketGrid').data('kendoGrid').dataSource.read();
                } else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function VoidJobTicketInvoice(id) {
    if (confirm('Are you sure, you want to void ?\nThe invoice balance will go to zero, and your customer won’t be \nable to pay it. You can’t undo this.')) {
        var _url = "/JobTicket/VoidJobTicketInvoice?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#InvoiceTrackerGrid').data('kendoGrid').dataSource.read();
                    $('#ApprovedJobTicketGrid').data('kendoGrid').dataSource.read();
                    $('#JobTicketGrid').data('kendoGrid').dataSource.read();
                } else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function AddEditJobTicketInvoicePaymentInfo(receivePaymentId, invoiceId, customerId) {
    var custId = parseInt(customerId);
    var _url = '/JobTicket/AddEditJobTicketInvoicePaymentInfo'
    $.ajax({
        url: _url,
        type: 'POST',
        data: { receivePaymentId: receivePaymentId, invoiceId: invoiceId, customerId: custId },
        success: function (result) {
            $("#JobTicketPaymentInfo .modal-body").html(result);
            $("#JobTicketPaymentInfo").modal('show');
            $("#JobTicketPaymentInfo").css('z-index', 9999);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

/*$('#fUpload').change(function () {*/
var f_data = new FormData();
var fileCollection = new Array;
$(document).on("change", "#fUpload", function (e) {
    if ($(this).closest('.MultipleInvoices').length > 0) {
        $(this).closest('.MultipleInvoices').find(".documents").prepend("");
        //var fileInput = document.querySelector('input[type="file"]');
        var fileInput = document.querySelector('.fUpload');
        //fileCollection = Array.from(fileInput.files);
        /* fileCollection.push(fileInput.files[0]);*/
        var html = "";
        var mainId = parseInt($(this).closest('.MultipleInvoices').find(".TabIndex").val()) - 1;
        var files = $(this).closest('.MultipleInvoices').find(".fUpload").prop("files");
        for (var i = 0; i < files.length; i++) {
            fileCollection.push(files[i]);
            f_data.append("files", files[i]);
            html += `<div class="row col-md-12 lstDoc" attr-mainId=${mainId} style = "margin-left:10px" >
                <input class="form-check-input mrchk" data-val="true" id="IsAttachtoEmail" name="IsAttachtoEmail" type="checkbox" value="true">
                    &emsp;
                    <label class="form-check-label" style="font-weight: 800;" for="IsAttachtoEmail">Attach to email</label>
                    &emsp;
                    <div class="btn btn-link img-name"
                        id="${files[i].name}" style="padding:unset !important">
                        ${files[i].name}
                    </div>&emsp;
                    <a href="javascript:void(0)"
                        onClick="removeDiv(this)" id='${files[i].name}'>
                        <i class="fas fa-times"></i>
                    </a>
                </div>`
        }
        $(this).closest('.MultipleInvoices').find(".documents").prepend(html);
    }
    else {
        $("#documents").prepend("");
        //var fileInput = document.querySelector('input[type="file"]');
        var fileInput = document.querySelector('.fUpload');
        //fileCollection = Array.from(fileInput.files);
        /* fileCollection.push(fileInput.files[0]);*/
        var html = "";
        var files = $('#fUpload').prop("files");
        for (var i = 0; i < files.length; i++) {
            fileCollection.push(files[i]);
            f_data.append("files", files[i]);
            html += `<div class="row col-md-5 lstDoc" style = "margin-left:10px" >
    <input class="form-check-input mrchk" data-val="true" id="IsAttachtoEmail" name="IsAttachtoEmail" type="checkbox" value="true">
        &emsp;
        <label class="form-check-label" style="font-weight: 800;" for="IsAttachtoEmail">Attach to email</label>
        &emsp;
        <div class="btn btn-link"
            id="${files[i].name}" style="padding:unset !important">
            ${files[i].name}
        </div>&emsp;
        <a href="javascript:void(0)"
            onClick="removeDiv(this)" id='${files[i].name}'>
            <i class="fas fa-times"></i>
        </a>
    </div>`
        }
        $("#documents").prepend(html);
    }
});

function removeDiv(that, Id) {
    if (Id != undefined || Id != 0) {

        var fileInput = document.querySelector('input[type="file"]');
        fileCollection = Array.from(fileInput.files);
        var demo = fileCollection.filter(function (obj) {
            return obj.name !== that.id;;
        })
        fileCollection = demo;
        $(that).closest('.lstDoc').remove();
        return;
    }
}

/*$('#singleDoc').change(function () {*/
$(document).on("change", "#singleDoc", function (e) {
    $("#documents").prepend("");
    //var fileInput = document.querySelector('input[type="file"]');
    var fileInput = document.querySelector('.singleDoc');
    //fileCollection = Array.from(fileInput.files);
    fileCollection.push(fileInput.files[0]);
    var html = "";
    var files = $('#singleDoc').prop("files");
    for (var i = 0; i < files.length; i++) {
        f_data.append("files", files[i]);
        html += '<div class="img-box mtp5"><div class="form-group position-relative text-center"><input class="form-check-input mrchk" data-val="true" id="IsAttachtoEmail" name="IsAttachtoEmail" type="checkbox" value="true"><label class="form-check-label" for="IsAttachtoEmail">Attach to email</label></div ><a href ="javascript:void(0)" onClick="removeDiv(this)" id=' + files[i].name + ' class="closeimg"><i class="fas fa-times"></i></a ><div class="file-img align-items-center d-table text-center w-100"><div class="d-table-cell align-middle"><i class="far fa-file-pdf"></i></div></div><div class="img-name" id=' + files[i].name + '>' + files[i].name + '</div></div>'
    }
    $("#documents").prepend(html);
});
$(document).on("change", "#CustomerId", function (e) {
    $("#CustomerEmail").val($(this).find('option:selected').attr("attr-email"));
    $("#BillingAddress").val($(this).find('option:selected').attr("attr-billingAddr"));
    var paymentTerm = $(this).find('option:selected').attr("attr-paymentterm");
    if (paymentTerm != undefined && paymentTerm != null && paymentTerm != '') {
        $("#PaymentCycleId").val(paymentTerm.toUpperCase());
        $("#PaymentCycleId").trigger('change');
    }
    else {
        $("#PaymentCycleId").val('');
        $("#PaymentCycleId").trigger('change');
    }
    //attr-billingAddr=""{item.CustomerAddress}""
    if ($('#IsStandalone').val() != 'True') {
        $("#InvoiceFileType").val($(this).find('option:selected').attr("attr-invtype"));
    }
    $("#tblItems tbody").html('');
    //var _url = '/JobTicket/FillICustomerPaymentCycle?customerId=' + $(this).val();
    //$.ajax({
    //    url: _url,
    //    type: "Get",
    //    dataType: "json",
    //    traditional: true,
    //    contentType: "application/json; charset=utf-8",
    //    success: function (response, Status, xhr) {
    //        if (response.Code == 200 && response.Data != undefined) {
    //            $("#PaymentCycleId").empty();
    //            $("#PaymentCycleId").append("<option value>-- Select --</option>");
    //            if (response.Data.ItemclassList.length > 0) {
    //                for (var i = 0; i < response.Data.ItemclassList.length; i++) {
    //                    $("#PaymentCycleId").append("<option value='" + response.Data.ItemclassList[i].Value + "'>" + response.Data.ItemclassList[i].Text + "</option>");
    //                }
    //            }
    //            if (response.Data.PaymentCycleId != null) {
    //                $('#PaymentCycleId').val(response.Data.PaymentCycleId.toUpperCase());
    //                $('#PaymentCycleId').trigger('change');
    //            }
    //        }
    //    },
    //    error: function () {
    //    }
    //});

    $("#lblSubTotal").text("0.00");
    $("#SubTotal").val(0.00);
    $('#SalesTaxId').val('');
    $("#hdnSalesTaxPercentage").text("0.000");
    $("#SalesTaxPercentage").val(0.000);
    $("#hdnSalesTaxAmount").text("0.000");
    $("#SalesTaxAmount").val(0.000);
    $("#lblTaxTotal").text("0.000");
    $("#TaxTotal").val(0.000);
    $("#lblTotal").text("0.00");
    $("#Total").val(0.00);
    $('#DiscountType').val('')
    $("#Discount").val(0.00);
    $("#lblDiscount").text("0.00");
    $("#lblGrandTotal").text("0.00");
    $("#GrandTotal").val(0.00);

});
$(document).on("blur", "#Discount", function (e) {
    CalculateDiscount();
});

$(document).on("change", "#DiscountType", function (e) {
    CalculateDiscount();
});

$(document).on("change", "#PaymentCycleId", function (e) {
    var selectedText = $("#PaymentCycleId").find(":selected").text();
    var regex = /\d+/;
    var paymentTerms = selectedText.match(regex)

    var InvoiceDate = $("#InvoiceDate").val();

    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { invoiceDate: InvoiceDate, Term: paymentTerms },
        url: '/JobTicket/GetInvoiceDueDate',
        success: function (res) {
            var ServiceStartDate = new Date(res.data)
            var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
            $("#DueDate").val(ServiceDate);
        }
    });
});


$(document).on("click", ".backBtnJTInvoice", function (e) {
    window.location.replace(window.location.href + "parentHorizontalTab2")
    location.reload();
});

var issaveAsSend = false;
$(document).on("click", "#IsSaveAnSend", function (e) {
    issaveAsSend = true;
});

$(document).on("submit", "#formJobTicketInvoiceSave", function (e) {
    JobTicketInvoiceValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function (arr, $form, options) {
            if (!form.valid()) {
                return false;
            }
            else {
                var saveArrayIndex = 0;
                $("#documents .lstDoc").each(function () {
                    //if ($(this).find(".IsEdit").length > 0) {
                    var docid = $(this).find(".DocumentId").val();
                    var filename = $(this).find(".FileName").val();
                    var isChecked = $(this).find("input[type='checkbox']").is(":checked") ? true : false;
                    arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].DocumentId", value: docid });
                    arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].FileName", value: filename });
                    arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                    saveArrayIndex++;
                    //}
                })
                for (var i = 0; i < fileCollection.length; i++) {
                    arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].file", value: fileCollection[i], type: "file" });
                    $("#documents .lstDoc").each(function () {
                        var isChecked = $(this).find("input[type='checkbox']").is(":checked") ? true : false;
                        if ($(this).find(".img-name").text().trim() == fileCollection[i].name.trim()) {
                            arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                        }
                        else {
                            if ($(this).find(".img-name").text() != undefined && $(this).find(".img-name").text() != '') {
                                arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                                arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].OriginalFileName", value: $(this).find(".OriginalFileName").val() });
                                arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].FileName", value: $(this).find(".FileName").val() });
                            }
                        }
                    })
                    saveArrayIndex++;
                }
                arr.push({ name: "IsSaveAndSend", value: issaveAsSend, type: "bool" });
                return true;
            }
        },
        success: function (res) {
            if (res.Code == 200) {
                var IsReload = $("#IsReload").val();

                window.location.href = "/JobTicket/Index?&isListlocation=Yes&isApprovedTickets=-1&tab=p3";

                //if (IsReload == undefined && IsReload != 1) {
                //    location.reload();
                //}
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


$(document).on("submit", "#formJobTicketInvoicePayment", function (e) {
    JobTicketInvoicePaymentValidation();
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
                $("#JobTicketPaymentInfo").modal('hide');
                $("#ItemDetails").modal('hide');
                /*$('#InvoiceTrackerGrid').data('kendoGrid').dataSource.read();*/
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.success("Internal Server Error", "Success");
        }
    });
    return false;
});

$(document).on("click", ".notification-close", function (e) {
    e.preventDefault();
    $('.notification-box').fadeOut();
});

function DeletePayment(that, id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/JobTicket/DeletePayment";
        $.ajax({
            url: _url,
            data: { Id: id },
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $(that).closest('tr').remove();
                }
                else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function JobTicketInvoicePaymentValidation() {
    $("#formJobTicketInvoicePayment").validate({
        rules: {
            PaymentMethodId: { required: true },
            PaymentDate: { required: true },
            DueDate: { required: true },
            //ConfirmationNo: { required: true },
            Amount: { required: true }
            //ReferenceNumber: { required: true },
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

function JobTicketInvoiceValidation() {
    $("#formJobTicketInvoiceSave").validate({
        rules: {
            CustomerId: { required: true },
            InvoiceNo: { required: true },
            InvoiceFileType: { required: true },
            InvoiceNo: { required: true },
            InvoiceDate: { required: true },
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

    jQuery.validator.addClassRules('ItemId', {
        required: true
    });
}

function TotalCalculation(that) {
    if ($(that).closest('.MultipleInvoices').length > 0) {
        var Qty = parseFloat($(that).closest("tr").find(".Quantity").val() ?? 0.00);
        var UnitPrice = parseFloat($(that).closest("tr").find(".UnitPrice").val() ?? 0.00);

        var Tax = 0;
        if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'False') {
            Tax = parseFloat($(that).closest("tr").find(".Tax").val() ?? 0.00);
        }
        else {
            Tax = 0.00;
        }

        var totalCost = Qty * UnitPrice;
        var SalesTaxAmount = parseFloat($('.SalesTaxPercentage').val() ?? 0.00);
        Tax = (totalCost * SalesTaxAmount) / 100;

        // Update the UI
        $(that).closest("tr").find(".Tax").val(parseFloat(Tax).toFixed(2));
        $(that).closest("tr").find(".Total").val(totalCost.toFixed(2));

        var subTotal = 0;
        var tax = 0;
        if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == "True") {
            $(that).closest('.MultipleInvoices').find("#tblItems tbody tr").each(function () {
                if ($(this).closest('tr').find('.IsBundle').val() == 'False' || $(this).closest('tr').find('.IsBundle').val() == false || $(this).closest('tr').find('.IsBundle').val() == 'false') {
                    if ($(this).find('.Total').val() != undefined) {
                        subTotal += parseFloat($(this).find('.Total').val());
                    }
                    if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'False') {
                        if ($(this).find('.Tax').val() != undefined) {
                            tax += parseFloat($(this).find('.Tax').val());
                        }
                    }
                }
            });
        } else {
            $(that).closest('.MultipleInvoices').find("#tblItems tbody tr").each(function () {
                if ($(this).find('.Total').val() != undefined) {
                    subTotal += parseFloat($(this).find('.Total').val());
                }
                if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'False') {
                    if ($(this).find('.Tax').val() != undefined) {
                        tax += parseFloat($(this).find('.Tax').val());
                    }
                }
            });
        }

        $(that).closest('.MultipleInvoices').find(".lblSubTotal").text('$ ' + subTotal.toFixed(2));
        $(that).closest('.MultipleInvoices').find(".SubTotal").val(subTotal.toFixed(2));

        if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'False') {
            $(that).closest('.MultipleInvoices').find(".lblTaxTotal").text(tax.toFixed(3));
            $(that).closest('.MultipleInvoices').find(".TaxTotal").val(tax.toFixed(2));
        }
        $(that).closest('.MultipleInvoices').find(".lblTotal").text((subTotal + tax).toFixed(2));
        $(that).closest('.MultipleInvoices').find(".AllTotal").val((subTotal + tax).toFixed(2));
        if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'True') {
            SalesTaxCalculation(that);
        }
        CalculateDiscount(that);
        // Is StandAlone Invoice
        if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == "True") {
            var currentTr = $(that).closest("tr")
            var currentBundle = currentTr.attr("data-bundle-name").replace(/\s+/g, "");
            if (currentBundle != "" && currentBundle != undefined) {
                var mainBundleTr = $(that).closest('.MultipleInvoices').find("#tblItemsBody").find("tr[data-bundle-name=" + currentBundle + "]");
                var sumTotal = 0;

                $(that).closest('.MultipleInvoices').find("#tblItemsBody").find("tr[data-bundle-name=" + currentBundle + "]").each(function () {
                    var totalValue = 0;
                    if ($(this).closest('tr').find('.IsBundle').val() == 'False' || $(this).closest('tr').find('.IsBundle').val() == false || $(this).closest('tr').find('.IsBundle').val() == 'false') {
                        totalValue = $(this).find("td input.Total").val().trim();
                        totalValue = parseFloat(totalValue.replace(/[^\d.-]/g, ''));
                        if (!isNaN(totalValue)) {
                            sumTotal += totalValue;
                        }
                    }
                });
                $(mainBundleTr).find(".BRateAmt").val(sumTotal.toFixed(2));
            }
        }
        else { // Create with JobTicket Invoice
            // Main Bundle Item Total& Rate Calculation
            var currentTr = $(that).closest("tr")
            var currentBundleId = currentTr.attr("data-bundle-id");
            if (currentBundleId != "" && currentBundleId != undefined) {
                var mainBundleTr = $(that).closest('.MultipleInvoices').find("#tblItemsBody").find("tr[data-id=" + currentBundleId + "]");
                var sumTotal = 0;

                $(that).closest('.MultipleInvoices').find("#tblItemsBody").find("tr[data-bundle-id=" + currentBundleId + "]").each(function () {
                    var totalValue = $(this).find("td input.Total").val().trim();
                    totalValue = parseFloat(totalValue.replace(/[^\d.-]/g, ''));
                    if (!isNaN(totalValue)) {
                        sumTotal += totalValue;
                    }
                });
                $(mainBundleTr).find(".BRateAmt").val(sumTotal.toFixed(2));
            }
        }
    }
    else {

        var Qty = parseFloat($(that).closest("tr").find(".Quantity").val() ?? 0.00);
        var UnitPrice = parseFloat($(that).closest("tr").find(".UnitPrice").val() ?? 0.00);

        var Tax = 0;
        if ($("#IsStandalone").val() == 'False') {
            Tax = parseFloat($(that).closest("tr").find(".Tax").val() ?? 0.00);
        }
        else {
            Tax = 0;
        }

        var totalCost = Qty * UnitPrice;
        var SalesTaxAmount = parseFloat($('.SalesTaxPercentage').val() ?? 0.00);
        Tax = (totalCost * SalesTaxAmount) / 100;

        // Update the UI
        $(that).closest("tr").find(".Tax").val(parseFloat(Tax).toFixed(2));
        $(that).closest("tr").find(".Total").val(totalCost.toFixed(2));

        var subTotal = 0;
        var tax = 0;
        if ($('#IsStandalone').val() == "True") {
            $("#tblItems tbody tr").each(function () {

                if ($(this).closest('tr').find('.IsBundle').val() == 'False' || $(this).closest('tr').find('.IsBundle').val() == false || $(this).closest('tr').find('.IsBundle').val() == 'false') {
                    if ($(this).find('.Total').val() != undefined) {
                        subTotal += parseFloat($(this).find('.Total').val());
                    }
                    if ($("#IsStandalone").val() == 'False') {
                        if ($(this).find('.Tax').val() != undefined) {
                            tax += parseFloat($(this).find('.Tax').val());
                        }
                    }
                }
            });
        } else {
            $("#tblItems tbody tr").each(function () {
                if ($(this).find('.Total').val() != undefined) {
                    subTotal += parseFloat($(this).find('.Total').val());
                }
                //if ($("#IsStandalone").val() == 'False') {
                if ($(this).find(".IsTaxApply").is(":checked")) {
                    if ($(this).find('.Tax').val() != undefined) {
                        tax += parseFloat($(this).find('.Tax').val());
                    }
                }
            });
        }

        $("#lblSubTotal").text('$ ' + subTotal.toFixed(2));
        $("#SubTotal").val(subTotal.toFixed(2));

        //if ($("#IsStandalone").val() == 'False') {
        $("#hdnSalesTaxAmount").text(tax.toFixed(3));
        $("#lblTaxTotal").text(tax.toFixed(3));
        $("#TaxTotal").val(tax.toFixed(2));
        // }
        $("#lblTotal").text((subTotal + tax).toFixed(2));
        $("#Total").val((subTotal + tax).toFixed(2));
        if ($("#IsStandalone").val() == 'True') {
            SalesTaxCalculation();
        }
        CalculateDiscount();
        // Is StandAlone Invoice
        if ($('#IsStandalone').val() == "True") {
            var currentTr = $(that).closest("tr")
            var currentBundle = currentTr.attr("data-bundle-name").replace(/\s+/g, "");
            if (currentBundle != "" && currentBundle != undefined) {
                var mainBundleTr = $("#tblItemsBody").find("tr[data-bundle-name=" + currentBundle + "]");
                var sumTotal = 0;

                $("#tblItemsBody").find("tr[data-bundle-name=" + currentBundle + "]").each(function () {
                    var totalValue = 0;
                    if ($(this).closest('tr').find('.IsBundle').val() == 'False' || $(this).closest('tr').find('.IsBundle').val() == false || $(this).closest('tr').find('.IsBundle').val() == 'false') {
                        totalValue = $(this).find("td input.Total").val().trim();
                        totalValue = parseFloat(totalValue.replace(/[^\d.-]/g, ''));
                        if (!isNaN(totalValue)) {
                            sumTotal += totalValue;
                        }
                    }
                });
                $(mainBundleTr).find(".BRateAmt").val(sumTotal.toFixed(2));
            }
        }
        else { // Create with JobTicket Invoice
            // Main Bundle Item Total& Rate Calculation
            var currentTr = $(that).closest("tr")
            var currentBundleId = currentTr.attr("data-bundle-id");
            if (currentBundleId != "" && currentBundleId != undefined) {
                var mainBundleTr = $("#tblItemsBody").find("tr[data-id=" + currentBundleId + "]");
                var sumTotal = 0;

                $("#tblItemsBody").find("tr[data-bundle-id=" + currentBundleId + "]").each(function () {
                    var totalValue = $(this).find("td input.Total").val().trim();
                    totalValue = parseFloat(totalValue.replace(/[^\d.-]/g, ''));
                    if (!isNaN(totalValue)) {
                        sumTotal += totalValue;
                    }
                });
                $(mainBundleTr).find(".BRateAmt").val(sumTotal.toFixed(2));
            }
        }
    }
}

function InvoiceRemoveRow(that) {
    $(that).closest('tr').remove();

    TotalCalculation(that);
};

function CalculateDiscount(that) {
    if (that != undefined && $(that).closest('.MultipleInvoices').length > 0) {
        var SubTotal = parseFloat($(that).closest('.MultipleInvoices').find(".SubTotal").val());
        var Tax = parseFloat($(that).closest('.MultipleInvoices').find(".TaxTotal").val());

        var ttl = SubTotal + Tax;
        $(that).closest('.MultipleInvoices').find(".AllTotal").val(ttl);
        $(that).closest('.MultipleInvoices').find(".lblTotal").text("$ " + ttl.toFixed(2));

        var discountType = $(that).closest('.MultipleInvoices').find(".DiscountType").val();
        var Discount = parseFloat($(that).closest('.MultipleInvoices').find(".Discount").val());

        Discount = isNaN(Discount) ? 0 : Discount;

        if (discountType == "0") {
            var disc = ((parseFloat($(that).closest('.MultipleInvoices').find(".AllTotal").val()) * Discount) / 100);
            $(that).closest('.MultipleInvoices').find(".lblDiscount").text("-$ " + disc.toFixed(2));
            $(that).closest('.MultipleInvoices').find(".lblGrandTotal").text("$ " + (parseFloat($(that).closest('.MultipleInvoices').find(".AllTotal").val()) - disc).toFixed(2));
            $(that).closest('.MultipleInvoices').find(".GrandTotal").val((parseFloat($(that).closest('.MultipleInvoices').find(".AllTotal").val()) - disc));
            $(that).closest('.MultipleInvoices').find(".TotalDiscount").val(disc);
        }
        else {
            $(that).closest('.MultipleInvoices').find(".lblDiscount").text("-$ " + Discount.toFixed(2));
            $(that).closest('.MultipleInvoices').find(".lblGrandTotal").text("$ " + (parseFloat($(that).closest('.MultipleInvoices').find(".AllTotal").val()) - Discount).toFixed(2));
            $(that).closest('.MultipleInvoices').find(".GrandTotal").val((parseFloat($(that).closest('.MultipleInvoices').find(".AllTotal").val()) - Discount));
            $(that).closest('.MultipleInvoices').find(".TotalDiscount").val(Discount);
        }
    }
    else {
        var SubTotal = parseFloat($("#SubTotal").val());
        var Tax = parseFloat($("#TaxTotal").val());

        var ttl = SubTotal + Tax;
        $("#Total").val(ttl);
        $("#lblTotal").text("$ " + ttl.toFixed(2));

        var discountType = $("#DiscountType").val();
        var Discount = parseFloat($("#Discount").val());

        Discount = isNaN(Discount) ? 0 : Discount;

        if (discountType == "0") {
            var disc = ((SubTotal * Discount) / 100).toFixed(2);
            $("#lblDiscount").text("-$ " + disc);
            $("#lblGrandTotal").text("$ " + ((SubTotal - disc) + Tax).toFixed(2));
            $("#GrandTotal").val(parseFloat(((SubTotal - disc) + Tax).toFixed(2)));
            $("#TotalDiscount").val(disc);
        }
        else {
            $("#lblDiscount").text("-$ " + Discount.toFixed(2));
            $("#lblGrandTotal").text("$ " + ((SubTotal - Discount) + Tax).toFixed(2));
            $("#GrandTotal").val((parseFloat(((SubTotal - Discount) + Tax).toFixed(2))));
            $("#TotalDiscount").val(Discount);
        }
    }
}

$(document).on("change", "#CustomerSalesTaxTypeId", function (e) {
    if (parseInt($(this).val()) == 4) {
        $(".divddlCusTax").removeClass("d-none");
        $(".divCusTax").removeClass("d-none");
        var _url = '/Customer/FillCustomTaxRates';
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CustomTaxRatesId").empty();
                    $("#CustomTaxRatesId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CustomTaxRatesId").append("<option attr-Tax='" + response.Data[i].TaxPercentage + "' value='" + response.Data[i].Id + "'>" + response.Data[i].CustomTaxName + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#CustomTaxRatesId").empty();
                    $("#CustomTaxRatesId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
    }
    else {
        $(".divddlCusTax").addClass("d-none");
        $(".divCusTax").addClass("d-none");

        if ($(this).val() == undefined || $(this).val() == '')
            return;

        if (parseInt($(this).val()) == 1) {
            if ($("#CustomerId").val() == undefined || $("#CustomerId").val() == '')
                return;
        }

        if (parseInt($(this).val()) == 2) {
            if ($("#LeaseLocationId").val() == undefined || $("#LeaseLocationId").val() == '')
                return;
        }

        if (parseInt($(this).val()) == 3) {
            if ($("#BranchLocationId").val() == undefined || $("#BranchLocationId").val() == '')
                return;
        }

        var cusId = $("#CustomerId").val();
        var CustomerSalesTaxTypeId = $(this).val();
        var leaseId = $("#LeaseLocationId").val();
        var branchLocationId = $("#BranchLocationId").val();

        var _url = '/JobTicket/GetTaxesByCustomerSalesTaxType';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { custId: cusId, CustomerSalesTaxTypeId: CustomerSalesTaxTypeId, leaseLocId: leaseId, branchLocationId: branchLocationId },
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#TaxPercentage").val(parseFloat(response.Data).toFixed(3));
                }
                else {
                    $("#TaxPercentage").val(0);
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
    }
});

$(document).on("click", ".AddJobTocketInvoiceDetail", function (e) {
    var CustomerId = $("#CustomerId").val();
    if (CustomerId == '' || CustomerId == undefined) {
        CustomerId = $(this).closest('.MultipleInvoices').find(".Customer").val();
        if (CustomerId == '' || CustomerId == undefined) {
            toastr.info("Please select Customer.", "Validation");
            return;
        }
    }
    AddNewItemInJTInvoice('', '', '', false, this);
});

function AddNewItemInJTInvoice(itemid, bundleid, bundlename, isbundleitem, that) {
    if (that != undefined && $(that).closest('.MultipleInvoices').length > 0) {
        var CustomerId = $(that).closest('.MultipleInvoices').find(".Customer").val();
        var index = 0;
        if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == "True" || $(that).closest('.MultipleInvoices').find(".IsStandalone").val() == true || $(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'true') {
            if ($(that).closest('.MultipleInvoices').find('.Id').val() == '00000000-0000-0000-0000-000000000000' || $(that).closest('.MultipleInvoices').find('.Id').val() == "") {
                index = $(that).closest('.MultipleInvoices').find('#tblItems tbody tr[data-bundle-id="00000000-0000-0000-0000-000000000000"]').length;
            } else {
                index = $(that).closest('.MultipleInvoices').find('#tblItems tbody tr').length;
            }
        } else {
            index = $('#tblItems tbody tr').length;
        }

        var bundleItemCount = $(that).closest('.MultipleInvoices').find('#tblItems tbody tr').filter(function () {
            return $(this).find(".IsBundleItem").val() === 'True';
        }).length;
        if (bundleItemCount != undefined && bundleItemCount > 0 && index > bundleItemCount) {
            index = index - bundleItemCount;
        }
        var IsStandalone = $(that).closest('.MultipleInvoices').find(".IsStandalone").val();
        var mainId = $('#' + $(that).closest('.MultipleInvoices').attr("id")).prev('input[name="JobTicketInvoiceViewModels.index"]').val();
        var _url = '/JobTicket/AddJobTocketInvoiceDetail';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { customerId: CustomerId, index: index, IsStandalone: IsStandalone, ItemId: itemid, BundleId: bundleid, BundleName: bundlename, IsBundleItem: isbundleitem, mainID: mainId },
            success: function (result) {
                $(that).closest('.MultipleInvoices').find('#tblItems tbody').append(result);
                $('#datetimepicker1, #datetimepicker2').datetimepicker({
                    format: 'MM/DD/YYYY'
                });

                //$('.ItemIdSelect2').select2({
                //    placeholder: "-- Select --",
                //    ajax: {
                //        url: '/JobTicket/GetItems',
                //        dataType: 'json',
                //        delay: 250,
                //        data: function (params) {
                //            return {
                //                searchTerm: params.term,
                //                page: params.page || 1
                //            };
                //        },
                //        processResults: function (data) {
                //            return {
                //                results: data.results,
                //                pagination: {
                //                    more: data.pagination.more
                //                }
                //            };
                //        }
                //    },
                //    minimumInputLength: 0,
                //    width: 'resolve',
                //    dropdownParent: $('#dropdown-container'),
                //    templateResult: function (item) {
                //        // Customize how results appear in the dropdown
                //        if (!item.id) {
                //            return item.text; // For the placeholder
                //        }
                //        const category = item.category ? item.category : ''; // Show blank if category is null
                //        return $(
                //            `<div style="display: flex; justify-content: space-between;">
                //            <span data-bundle="${item.isbundle}">${item.text}</span>
                //            <small class="text-muted">${category}</small>
                //        </div>`
                //        );
                //    },
                //    templateSelection: function (item) {
                //        // Customize how selected item appears
                //        if (!item.id) {
                //            return item.text; // For the placeholder
                //        }
                //        const category = item.category ? ` (${item.category})` : '';
                //        return `${item.text}${category}`;
                //    }
                //});
                $('#ItemId').val(itemid).trigger('change');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
    else {
        var CustomerId = $("#CustomerId").val();
        var index = 0;
        if ($('#IsStandalone').val() == "True" || $('#IsStandalone').val() == true || $('#IsStandalone').val() == 'true') {
            if ($('#Id').val() == '00000000-0000-0000-0000-000000000000' || $('#Id').val() == "") {
                index = $('#tblItems tbody tr[data-bundle-id="00000000-0000-0000-0000-000000000000"]').length;
            } else {
                index = $('#tblItems tbody tr').length;
            }
        } else {
            index = $('#tblItems tbody tr').length;
        }

        var bundleItemCount = $('#tblItems tbody tr').filter(function () {
            return $(this).find(".IsBundleItem").val() === 'True';
        }).length;
        if (bundleItemCount != undefined && bundleItemCount > 0 && index > bundleItemCount) {
            index = index - bundleItemCount;
        }
        var IsStandalone = $('#IsStandalone').val();

        var _url = '/JobTicket/AddJobTocketInvoiceDetail';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { customerId: CustomerId, index: index, IsStandalone: IsStandalone, ItemId: itemid, BundleId: bundleid, BundleName: bundlename, IsBundleItem: isbundleitem },
            success: function (result) {
                $('#tblItems tbody').append(result);
                $('#datetimepicker1, #datetimepicker2').datetimepicker({
                    format: 'MM/DD/YYYY'
                });

                $('.ItemIdSelect2').select2({
                    placeholder: "-- Select --",
                    ajax: {
                        url: '/JobTicket/GetItems',
                        dataType: 'json',
                        delay: 250,
                        data: function (params) {
                            return {
                                searchTerm: params.term,
                                page: params.page || 1
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: data.results,
                                pagination: {
                                    more: data.pagination.more
                                }
                            };
                        }
                    },
                    minimumInputLength: 0,
                    width: 'resolve',
                    dropdownParent: $('#dropdown-container'),
                    templateResult: function (item) {
                        // Customize how results appear in the dropdown
                        if (!item.id) {
                            return item.text; // For the placeholder
                        }
                        const category = item.category ? item.category : ''; // Show blank if category is null
                        return $(
                            `<div style="display: flex; justify-content: space-between;">
                             <input type="hidden" value="${item.itemclassid}" class="itemClassId">
                            <span data-bundle="${item.isbundle}">${item.text}</span>
                            <small class="text-muted">${category}</small>
                        </div>`
                        );
                    },
                    templateSelection: function (item) {
                        // Customize how selected item appears
                        if (!item.id) {
                            return item.text; // For the placeholder
                        }
                        const category = item.category ? ` (${item.category})` : '';
                        return `${item.text}${category}`;
                    }
                });
                $('#ItemId').val(itemid).trigger('change');
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function FillItemDescription(that) {
    var itemdesc = $(that).closest("tr").find(".ItemId option:selected").attr("attr-itemdescription");
    $(that).closest("tr").find(".ItemDescription").val(itemdesc);
    GetRate(that);
}


function GetRate(that) {
    var customerId = $("#CustomerId").val();
    var itemCodeId = $(that).closest("tr").find(".ItemId").val()
    $(that).closest("tr").find(".UOMId").val($(that).val());
    $(that).closest("tr").find(".UOMName").val($(that).find(':selected').text());
    var uomId = $(that).closest("tr").find(".UOMId").val()
    if (customerId == '' || customerId == undefined || itemCodeId == '' || itemCodeId == undefined || uomId == '' || uomId == undefined) {
        $(that).closest("tr").find(".UnitPrice").val(0.00);
        SetData();
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { itemCodeId: itemCodeId, uomId: uomId, customerId: customerId },
        url: '/JobTicket/GetRates',
        success: function (res) {
            if (res != null && res != undefined) {
                $(that).closest("tr").find(".UnitPrice").val(parseFloat(res.data).toFixed(2));
                SetData(that);
                TotalCalculation(that);
            }
            else {
                $(that).closest("tr").find(".UnitPrice").val(0.00);
                SetData(that);
                TotalCalculation(that);
            }
        },
        error: function (e) {
            $(that).closest("tr").find(".UnitPrice").val(0.00);
            SetData(that);

        }
    });
}

function SetData(that) {
    $(that).closest("tr").find(".ItemId").val($(that).closest("tr").find(".ItemId").val());
    $(that).closest("tr").find(".ItemName").val($(that).closest("tr").find(".ItemId option:selected").text());
    $(that).closest("tr").find(".UOMId").val($(that).closest("tr").find(".UOMId").val());
    $(that).closest("tr").find(".UOMName").val($(that).closest("tr").find(".UOMId option:selected").text());
}

if ($('#SalesTaxIdValue').val() == '') {
    $('#SalesTaxId').val('');
}

$(document).on("click", "#AddSalesTaxPopUp .close, #AddSalesTaxPopUp #btnCancel", function (e) {
    if ($('#SalesTaxIdValue').val() == '') {
        $('#SalesTaxId').val('');
    }
    else {
        $('#SalesTaxId').val($('#SalesTaxIdValue').val());
    }
});

$(document).on("change", "#SalesTaxId", function (e) {

    var salesTaxId = $(this).val();

    if (salesTaxId == undefined || salesTaxId == '') {
        $('.SalesTaxAmount').val(0.00);
        $('#hdnSalesTaxPercentage').text(0.00);
        $('.SalesTaxPercentage').val(0.00);
        $('#hdnSalesTaxAmount').text(0.00);
        return false;
    }
    if (salesTaxId != undefined && salesTaxId == "-1") {
        var _url = '/PurchaseOrder/AddSalesTax';
        $.ajax({
            url: _url,
            type: 'GET',
            data: {},
            success: function (result) {
                $("#AddSalesTaxPopUp").modal('show');
                $("#AddSalesTaxPopUp .modal-title").html("Add Sales Tax");
                $("#AddSalesTaxPopUp .modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }

    var _url = '/PurchaseOrder/GetSalesTaxDetail';
    $.ajax({
        url: _url,
        type: 'Get',
        data: { salesTaxId: salesTaxId },
        success: function (res) {
            if (res.Code == 200 && res.Data != null) {
                var subTotal = parseFloat($('#lblSubTotal').text().replace('$', ''));
                var salesTaxPercenatge = parseFloat(res.Data.Tax);
                var salesTaxAmount = subTotal * salesTaxPercenatge / 100;
                $('#hdnSalesTaxPercentage').text(salesTaxPercenatge.toFixed(2));
                $('.SalesTaxPercentage').val(salesTaxPercenatge.toFixed(4));
                CalculateDiscount();
                RowWiseTaxCalculation();
            }
            else {
                $('#SalesTaxPercentage').text('');
                $('.SalesTaxAmount').val(0);
                $('.SalesTaxPercentage').val(0);
                CalculateDiscount();
            }
        },
        error: function (jqXHR) {
            $('#SalesTaxPercentage').text('');
            $('#SalesTaxAmount').val(0);

        }
    });
});

$(document).on("submit", "#formSalesTax", function (e) {
    SalesTaxValidation();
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
            if (res.Code == 200 && res.Data != null) {
                toastr.success(res.Message, "Success");
                var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#AddSalesTaxPopUp #SalesTaxName").val() + " </option>";
                $("#AddSalesTaxPopUp #SalesTaxName").val('');
                $("#AddSalesTaxPopUp").modal('hide');
                $("#SalesTaxId").append(optionAddhtml);
                $("#SalesTaxId").val(res.Data);
                $("#SalesTaxId").trigger("change");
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
$(document).on("click", "#AddSalesTaxPopUp #btnCancel", function (e) {
    $("#AddSalesTaxPopUp").modal('hide');
});


if ($("#SalesTaxIdValue").val() != '' && $("#SalesTaxId option[value='" + $("#SalesTaxIdValue").val() + "']").length > 0)
    $("#SalesTaxId").trigger("change");

function SalesTaxValidation() {
    $("#formSalesTax").validate({
        rules: {
            SalesTaxName: { required: true },
            Tax: { required: true },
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

function SalesTaxCalculation(that) {
    if (that != undefined && $(that).closest('.MultipleInvoices').length > 0) {
        var subTotal = parseFloat($(that).closest('.MultipleInvoices').find(".lblSubTotal").text().replace('$', ''));
        var salesTaxPercenatge = parseFloat($(that).closest('.MultipleInvoices').find(".SalesTaxPercentage").val()).toFixed(2);
        var salesTaxAmount = subTotal * salesTaxPercenatge / 100;
        $(that).closest('.MultipleInvoices').find(".hdnSalesTaxPercentage").text(salesTaxPercenatge);
        $(that).closest('.MultipleInvoices').find(".SalesTaxPercentage").val(salesTaxPercenatge);
        RowWiseTaxCalculation(that);
    }
    else {
        var subTotal = parseFloat($('#lblSubTotal').text().replace('$', ''));
        var salesTaxPercenatge = parseFloat($('.SalesTaxPercentage').val()).toFixed(2);
        var salesTaxAmount = subTotal * salesTaxPercenatge / 100;
        $('#hdnSalesTaxPercentage').text(salesTaxPercenatge);
        $('.SalesTaxPercentage').val(salesTaxPercenatge);
        RowWiseTaxCalculation();
    }
};


function RowWiseTaxCalculation(that) {
    if (that != undefined && $(that).closest('.MultipleInvoices').length > 0) {

        $(that).closest('.MultipleInvoices').find("#tblItems tbody tr").each(function () {
            var total = parseFloat($(this).find('.Total').val());
            var taxPercentage = parseFloat($('.SalesTaxPercentage').val())

            var tax = (total * taxPercentage) / 100;
            $(this).find('.Tax').val(parseFloat(tax).toFixed(2))
            $(this).find('.taxamount').text(parseFloat(tax).toFixed(2))

            //if ($("#IsStandalone").val() == 'True') {
            if ($(this).closest('tr').find(".IsTaxApply").is(":checked")) {
                var taxtotal = parseFloat($(that).closest('.MultipleInvoices').find(".TaxTotal").val());
                var finalTax = taxtotal + tax;
                var finaltaxparse = parseFloat(finalTax).toFixed(2);
                $(that).closest('.MultipleInvoices').find(".lblTaxTotal").text(finaltaxparse);
                $(that).closest('.MultipleInvoices').find(".TaxTotal").val(finaltaxparse);
            }
            //}
        });

        RowWiseTaxApplyOrNotCalculation(that);
    }
    else {

        $("#tblItems tbody tr").each(function () {
            var total = parseFloat($(this).find('.Total').val());
            var taxPercentage = parseFloat($('.SalesTaxPercentage').val())

            var tax = (total * taxPercentage) / 100;
            $(this).find('.Tax').val(parseFloat(tax).toFixed(2))
            $(this).find('.taxamount').text(parseFloat(tax).toFixed(2))

            //if ($("#IsStandalone").val() == 'True') {
            if ($(this).closest('tr').find(".IsTaxApply").is(":checked")) {
                var taxtotal = parseFloat($("#TaxTotal").val());
                var finalTax = taxtotal + tax;
                var finaltaxparse = parseFloat(finalTax).toFixed(2);
                $("#lblTaxTotal").text('$ ' + finaltaxparse);
                $("#TaxTotal").val(finaltaxparse);
            }
            //}
        });

        RowWiseTaxApplyOrNotCalculation();
    }
};

function taxCheck(that) {
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
        var tax = parseFloat($(that).closest('tr').find('.Tax').val());
        var taxtotal = parseFloat($("#TaxTotal").val());
        var finalTax = taxtotal + tax;
        var finaltaxparse = parseFloat(finalTax).toFixed(2);

        $('#hdnSalesTaxAmount').text('$ ' + finaltaxparse);
        $('.SalesTaxAmount').val(finaltaxparse);

        $("#lblTaxTotal").text('$ ' + finaltaxparse);
        $("#TaxTotal").val(finaltaxparse);

        var total = parseFloat($("#Total").val());
        var finaltotal = parseFloat(total) + parseFloat(tax);
        var finaltotalparse = parseFloat(finaltotal).toFixed(2);

        $("#lblTotal").text(finaltotalparse);
        $("#Total").val(finaltotalparse);
    } else {
        var tax = parseFloat($(that).closest('tr').find('.Tax').val());
        var taxtotal = parseFloat($("#TaxTotal").val());
        var finalTax = taxtotal - tax;
        var finaltaxparse = parseFloat(finalTax).toFixed(2);

        $('#hdnSalesTaxAmount').text('$ ' + finaltaxparse);
        $('.SalesTaxAmount').val(finaltaxparse);

        $("#lblTaxTotal").text('$ ' + finaltaxparse);
        $("#TaxTotal").val(finaltaxparse);

        var total = parseFloat($("#Total").val());
        var finaltotal = parseFloat(total) - parseFloat(tax);
        var finaltotalparse = parseFloat(finaltotal).toFixed(2);

        $("#lblTotal").text(finaltotalparse);
        $("#Total").val(finaltotalparse);
    }
    CalculateDiscount();
}

function RowWiseTaxApplyOrNotCalculation(that) {
    if (that != undefined && $(that).closest('.MultipleInvoices').length > 0) {

        var taxtotal = 0;
        $(that).closest('.MultipleInvoices').find("#tblItems tbody tr").each(function () {
            var total = parseFloat($(this).find('.Total').val());
            var taxPercentage = parseFloat($(that).closest('.MultipleInvoices').find("..SalesTaxPercentage").val())

            var tax = (total * taxPercentage) / 100;
            if ($(that).closest('.MultipleInvoices').find(".IsStandalone").val() == 'True') {
                if ($(this).closest('tr').find(".IsTaxApply").is(":checked")) {
                    taxtotal = taxtotal + tax;
                }
            }
        });
        var final = parseFloat(taxtotal).toFixed(2);
        $(that).closest('.MultipleInvoices').find(".lblTaxTotal").text(final);
        $(that).closest('.MultipleInvoices').find(".TaxTotal").val(final);

        $(that).closest('.MultipleInvoices').find(".hdnSalesTaxAmount").text('$ ' + final);
        $(that).closest('.MultipleInvoices').find(".SalesTaxAmount").val(final);

        var total = parseFloat($(that).closest('.MultipleInvoices').find(".SubTotal").val());
        var finaltotal = parseFloat(total) + parseFloat(final);
        var finaltotalparse = parseFloat(finaltotal).toFixed(2);

        $(that).closest('.MultipleInvoices').find(".lblTotal").text(finaltotalparse);
        $(that).closest('.MultipleInvoices').find(".AllTotal").val(finaltotalparse);

        var disc = parseFloat($(that).closest('.MultipleInvoices').find(".Discount").val());
        if (isNaN(disc)) {
            disc = 0;
        }
        var Gtotal = finaltotalparse - disc;
        var grandtotal = parseFloat(Gtotal).toFixed(2);
        $(that).closest('.MultipleInvoices').find(".lblGrandTotal").text("$ " + grandtotal);
        $(that).closest('.MultipleInvoices').find(".GrandTotal").val(grandtotal);
    }
    else {
        var subtotal = 0.00;
        var taxableSubtotal = 0.00;
        var taxtotal = 0.00;

        $("#tblItems tbody tr").each(function () {
            var total = parseFloat($(this).find('.Total').val()) || 0.00;
            subtotal = parseFloat((subtotal + total).toFixed(2));
            if ($(this).closest('tr').find(".IsTaxApply").is(":checked")) {
                taxableSubtotal = parseFloat((taxableSubtotal + total).toFixed(2));
            }
        });

        var disc = parseFloat($("#Discount").val());
        if (isNaN(disc)) disc = 0.00;
        var discountType = $("#DiscountType").val();

        var discountAmount = 0.00;
        if (discountType == "0") {
            discountAmount = parseFloat(((subtotal * disc) / 100).toFixed(2));
        } else {
            discountAmount = parseFloat(disc.toFixed(2));
        }

        var taxableDiscountShare = 0.00;
        if (subtotal > 0.00) {
            taxableDiscountShare = parseFloat(((discountAmount * taxableSubtotal) / subtotal).toFixed(2));
        }

        var taxableBase = parseFloat((taxableSubtotal - taxableDiscountShare).toFixed(2));
        if (taxableBase < 0.00) taxableBase = 0.00;

        var taxPercentage = parseFloat($('.SalesTaxPercentage').val()) || 0.00;
        taxtotal = parseFloat(((taxableBase * taxPercentage) / 100).toFixed(2));
        if (taxtotal < 0.00) taxtotal = 0.00;

        var netSubtotal = parseFloat((subtotal - discountAmount).toFixed(2));
        if (netSubtotal < 0.00) netSubtotal = 0.00;

        var totalWithTax = parseFloat((subtotal + taxtotal).toFixed(2));
        var grandtotal = parseFloat((netSubtotal + taxtotal).toFixed(2));

        $("#lblTaxTotal").text('$ ' + taxtotal.toFixed(2));
        $('#hdnSalesTaxAmount').text('$ ' + taxtotal.toFixed(2));
        $("#TaxTotal").val(taxtotal.toFixed(2));

        $("#lblTotal").text('$ ' + totalWithTax.toFixed(2));
        $("#Total").val(totalWithTax.toFixed(2));

        $("#lblGrandTotal").text('$ ' + grandtotal.toFixed(2));
        $("#GrandTotal").val(grandtotal.toFixed(2));
    }
};

function SendInvoiceToCustomer(InvoiceId) {
    $.ajax({
        type: "GET",
        data: { invoiceId: InvoiceId },
        url: '/JobTicket/SendInvoiceToCustomer',
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
            }
            else {
                toastr.error(res.Message, "Error");
            }
        },
        error: function (jqXHR) {
            toastr.error("Internal server error", "Error");
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SendInvoiceSummaryToCustomer() {
    var InvoiceId = $("#invoiceLinkModal #InvoiceId").val();
    var InvoiceLink = $("#invoiceLinkModal #InvoiceLink").val();
    if (InvoiceId != undefined && InvoiceId != '' && InvoiceLink != undefined && InvoiceLink != '') {
        $.ajax({
            type: "GET",
            data: { invoiceId: InvoiceId, summaryUrl: InvoiceLink },
            url: '/JobTicket/SendInvoiceSummaryToCustomer',
            success: function (res) {
                if (res.Code == 200) {
                    $("#invoiceLinkModal").modal("hide");
                    toastr.success(res.Message, "Success");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}


$(document).on("change", "#DepertmentId", function (e) {

    if ($("#DepertmentId").val() == '' || $("#DepertmentId").val() == undefined) {
        $("#BillingTypeId").empty();
        $("#BillingTypeId").append("<option value>-- Select --</option>");
        $("#JobClassTypeId").empty();
        $("#JobClassTypeId").append("<option value>-- Select --</option>");
        return;
    }

    var branchLocationId = $("#DepertmentId").val();
    var _url = '/JobTicket/GetBranchMappingData';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { branchLocationId: branchLocationId },
        success: function (response) {
            if (response.Code == 200) {

                $("#BillingTypeId").empty();
                $("#BillingTypeId").append("<option value>-- Select --</option>");
                if (response.Data.ListOfBillingType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfBillingType.length; i++) {
                        $("#BillingTypeId").append("<option value='" + response.Data.ListOfBillingType[i].Value + "'>" + response.Data.ListOfBillingType[i].Text + "</option>");
                    }
                }

                $("#JobClassTypeId").empty();
                $("#JobClassTypeId").append("<option value>-- Select --</option>");
                if (response.Data.ListOfJobClassType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfJobClassType.length; i++) {
                        $("#JobClassTypeId").append("<option data-tax='" + response.Data.ListOfJobClassType[i].IsTaxable + "' value='" + response.Data.ListOfJobClassType[i].Value + "'>" + response.Data.ListOfJobClassType[i].Text + "</option>");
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


/*New js logic for multi invoices*/
function Previous(prevId, id) {
    $("#" + prevId).addClass("d-none");
    $("#" + id).removeClass("d-none");
}

function Next(prevId, id) {
    JobTicketMultiInvoiceValidation();
    var form = $('#formJobTicketInvoiceMultiSave');
    if (!form.valid()) {
        return false;
    }
    else {
        $("#" + prevId).addClass("d-none");
        $("#" + id).removeClass("d-none");
    }
}


function closeAllSelect2Dropdowns() {
    $(".ItemIdSelect2").each(function () {
        var $this = $(this);
        if ($this.data("select2")) {
            $this.select2('destroy');
        }
    });
}

$(document).on("change", ".Customer", function (e) {

    $(this).closest('.MultipleInvoices').find(".CustomerEmail").val($(this).find('option:selected').attr("attr-email"));
    $(this).closest('.MultipleInvoices').find(".BillingAddress").val($(this).find('option:selected').attr("attr-billingAddr"));
    if ($(this).closest('.MultipleInvoices').find('.IsStandalone').val() != 'True') {
        $(this).closest('.MultipleInvoices').find(".InvoiceFileType").val($(this).find('option:selected').attr("attr-invtype"));
    }
    var paymentTerm = $(this).find('option:selected').attr("attr-paymentterm");
    if (paymentTerm != undefined && paymentTerm != null && paymentTerm != '') {
        $(this).closest('.MultipleInvoices').find(".PaymentCycleId").val(paymentTerm.toUpperCase());
        $(this).closest('.MultipleInvoices').find(".PaymentCycleId").trigger('change');
    }
    else {
        $(this).closest('.MultipleInvoices').find(".PaymentCycleId").val('');
        $(this).closest('.MultipleInvoices').find(".PaymentCycleId").trigger('change');
    }

    $(this).closest('.MultipleInvoices').find("#tblItems tbody").html('');
    //var _url = '/JobTicket/FillICustomerPaymentCycle?customerId=' + $(this).val();
    //$.ajax({
    //    url: _url,
    //    type: "Get",
    //    dataType: "json",
    //    traditional: true,
    //    contentType: "application/json; charset=utf-8",
    //    success: function (response, Status, xhr) {
    //        if (response.Code == 200 && response.Data != undefined) {
    //            $("#PaymentCycleId").empty();
    //            $("#PaymentCycleId").append("<option value>-- Select --</option>");
    //            if (response.Data.ItemclassList.length > 0) {
    //                for (var i = 0; i < response.Data.ItemclassList.length; i++) {
    //                    $("#PaymentCycleId").append("<option value='" + response.Data.ItemclassList[i].Value + "'>" + response.Data.ItemclassList[i].Text + "</option>");
    //                }
    //            }
    //            if (response.Data.PaymentCycleId != null) {
    //                $('#PaymentCycleId').val(response.Data.PaymentCycleId.toUpperCase());
    //                $('#PaymentCycleId').trigger('change');
    //            }
    //        }
    //    },
    //    error: function () {
    //    }
    //});

    $(this).closest('.MultipleInvoices').find("#lblSubTotal").text("0.00");
    $(this).closest('.MultipleInvoices').find("#SubTotal").val(0.00);
    $(this).closest('.MultipleInvoices').find('#SalesTaxId').val('');
    $(this).closest('.MultipleInvoices').find("#hdnSalesTaxPercentage").text("0.000");
    $(this).closest('.MultipleInvoices').find("#SalesTaxPercentage").val(0.000);
    $(this).closest('.MultipleInvoices').find("#hdnSalesTaxAmount").text("0.000");
    $(this).closest('.MultipleInvoices').find("#SalesTaxAmount").val(0.000);
    $(this).closest('.MultipleInvoices').find("#lblTaxTotal").text("0.000");
    $(this).closest('.MultipleInvoices').find("#TaxTotal").val(0.000);
    $(this).closest('.MultipleInvoices').find("#lblTotal").text("0.00");
    $(this).closest('.MultipleInvoices').find("#Total").val(0.00);
    $(this).closest('.MultipleInvoices').find('#DiscountType').val('')
    $(this).closest('.MultipleInvoices').find("#Discount").val(0.00);
    $(this).closest('.MultipleInvoices').find("#lblDiscount").text("0.00");
    $(this).closest('.MultipleInvoices').find("#lblGrandTotal").text("0.00");
    $(this).closest('.MultipleInvoices').find("#GrandTotal").val(0.00);

});

$(document).on("change", ".PaymentCycleId", function (e) {
    var that = this;
    var selectedText = $(this).find(":selected").text();
    var regex = /\d+/;
    var paymentTerms = selectedText.match(regex)

    var InvoiceDate = $(this).closest('.MultipleInvoices').find(".InvoiceDate").val();

    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { invoiceDate: InvoiceDate, Term: paymentTerms },
        url: '/JobTicket/GetInvoiceDueDate',
        success: function (res) {
            var ServiceStartDate = new Date(res.data)
            var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
            $(that).closest('.MultipleInvoices').find(".DueDate").val(ServiceDate);
        }
    });
});

function JobTicketMultiInvoiceValidation() {
    $("#formJobTicketInvoiceMultiSave").validate({
        rules: {
            CustomerId: { required: true },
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

    jQuery.validator.addClassRules('Customer', {
        required: true
    });
    jQuery.validator.addClassRules('DocNumber', {
        required: true
    });
    jQuery.validator.addClassRules('InvoiceFileType', {
        required: true
    });
    jQuery.validator.addClassRules('InvoiceDate', {
        required: true
    });
    jQuery.validator.addClassRules('ItemId', {
        required: true
    });
}

$(document).on("submit", "#formJobTicketInvoiceMultiSave", function (e) {
    e.preventDefault();
    var clickedButton = $(e.originalEvent.submitter);

    var IsLast = clickedButton.attr("attr-islast");
    if (IsLast == "false" || IsLast == "False") {
        var currentId = clickedButton.attr("attr-currentid");
        var nextId = clickedButton.attr("attr-nextid");
    }
    var mainCurrentId = clickedButton.attr("attr-maincurrentid");

    $("#mainCurrentId").val(mainCurrentId);

    JobTicketMultiInvoiceValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function (arr, $form, options) {
            if (!form.valid()) {
                return false;
            }
            else {
                var saveArrayIndex = 0;
                $("#documents .lstDoc").each(function () {
                    if ($(this).find(".IsEdit").length > 0) {
                        if ($(this).closest('.MultipleInvoices').length > 0) {
                            var mainId = $('#' + $(this).closest('.MultipleInvoices').attr("id")).prev('input[name="JobTicketInvoiceViewModels.index"]').val();

                            var docid = $(this).find(".DocumentId").val();
                            var filename = $(this).find(".FileName").val();
                            var isChecked = $(this).find("input[type='checkbox']").is(":checked") ? true : false;
                            arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].DocumentId", value: docid });
                            arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].FileName", value: filename });
                            arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                            saveArrayIndex++;
                        }
                        else {
                            var mainId = $('#' + $(this).closest('.MultipleInvoices').attr("id")).prev('input[name="JobTicketInvoiceViewModels.index"]').val();
                            var docid = $(this).find(".DocumentId").val();
                            var filename = $(this).find(".FileName").val();
                            var isChecked = $(this).find("input[type='checkbox']").is(":checked") ? true : false;
                            arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].DocumentId", value: docid });
                            arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].FileName", value: filename });
                            arr.push({ name: "InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                            saveArrayIndex++;
                        }
                    }
                })
                for (var i = 0; i < fileCollection.length; i++) {
                    //arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].file", value: file, type: "file" });
                    $("#documents .lstDoc").each(function () {
                        if ($(this).closest('.MultipleInvoices').length > 0) {
                            var mainId = $('#' + $(this).closest('.MultipleInvoices').attr("id")).prev('input[name="JobTicketInvoiceViewModels.index"]').val();
                            var isChecked = $(this).find("input[type='checkbox']").is(":checked") ? true : false;
                            if ($(this).find(".img-name").text().trim() == fileCollection[i].name.trim()) {
                                arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].file", value: fileCollection[i], type: "file" });
                                arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                            }
                            else {
                                if ($(this).find(".img-name").text() != undefined && $(this).find(".img-name").text() != '') {
                                    arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                                    arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].OriginalFileName", value: $(this).find(".OriginalFileName").val() });
                                    arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].FileName", value: $(this).find(".FileName").val() });
                                }
                            }
                        }
                        else {
                            var isChecked = $(this).find("input[type='checkbox']").is(":checked") ? true : false;
                            if ($(this).find(".img-name").text().trim() == fileCollection[i].name.trim()) {
                                arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].file", value: fileCollection[i], type: "file" });
                                arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                                arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].OriginalFileName", value: $(this).find(".OriginalFileName").val() });
                                arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].FileName", value: $(this).find(".FileName").val() });
                            }
                            else {
                                if ($(this).find(".img-name").text() != undefined && $(this).find(".img-name").text() != '') {
                                    arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].IsAttachToEmail", value: isChecked });
                                    arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].OriginalFileName", value: $(this).find(".OriginalFileName").val() });
                                    arr.push({ name: "JobTicketInvoiceViewModels[" + mainId + "].InvoiceDocument[" + saveArrayIndex + "].FileName", value: $(this).find(".FileName").val() });
                                }
                            }
                        }
                    })
                    saveArrayIndex++;
                }
                arr.push({ name: "IsSaveAndSend", value: issaveAsSend, type: "bool" });
                return true;
            }
        },
        success: function (res) {
            if (res.Code == 200) {
                //var IsReload = $("#IsReload").val();
                toastr.success(res.Message, "Success");
                if (IsLast == "true" || IsLast == "True") {
                    window.location.href = "/JobTicket/Index?&isListlocation=Yes&isApprovedTickets=-1&tab=p3";
                }
                else {
                    $("#" + currentId).addClass("d-none");
                    $("#" + nextId).removeClass("d-none");
                }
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