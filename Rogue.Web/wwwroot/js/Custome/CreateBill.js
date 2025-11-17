

//for item lazy loading
function formatOptionITEM(item) {
    // Customize how results appear in the dropdown
    if (!item.id) {
        return item.text; // For the placeholder
    }
    const category = item.category ? item.category : ''; // Show blank if category is null
    return $(
        `<div style="display: flex; justify-content: space-between;">
                        <span>${item.text}</span>
                        <small class="text-muted">${category}</small>
                    </div>`
    );
}

//for item lazy loading 
function formatSelectionITEM(item) {
    // Customize how selected item appears
    if (!item.id) {
        return item.text; // For the placeholder
    }
    const category = item.category ? ` (${item.category})` : '';
    return `${item.text}${category}`;
}

$(document).ready(function () {

    // for lazy loading item dropdown 
    $(document).on("focus", ".ItemDescription", function (e) {
        var $this = $(this);
        // Check if Select2 is already initialized
        if (!$this.data("select2")) {
            $this.select2({
                ajax: {
                    url: '/PurchaseOrder/GetItems', // Replace with your API endpoint
                    dataType: 'json',
                    delay: 250,
                    data: function (params) {
                        return {
                            searchTerm: params.term || '',
                            page: params.page || 1,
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
                templateResult: formatOptionITEM,   // Custom template for options in the dropdown
                templateSelection: formatSelectionITEM, // Custom template for selected value
                escapeMarkup: function (markup) {
                    return markup;
                }
            });

            $this.select2("open");
        }
    });


    $(document).on("focus", ".GLCodeId", function (e) {
        var $this = $(this);
        // Check if Select2 is already initialized
        if (!$this.data("select2")) {
            $this.select2({
                ajax: {
                    url: '/PurchaseOrder/GetNextGLCodes', // Replace with your API endpoint
                    dataType: 'json',
                    delay: 250,
                    data: function (params) {
                        return {
                            searchTerm: params.term || '',
                            page: params.page || 0,
                            pageSize: 25,
                            crntGlCodeId: $(this).closest('tr').find('.clsGlCode').val()
                        };
                    },
                    processResults: function (data) {
                        const items = buildHierarchy(data.results);
                        return {
                            results: items.map(item => ({
                                id: item.id,            // Unique identifier for each option
                                text: item.text,        // Text to display
                                parentInfo: item.parentInfo, // Additional info for display
                                depth: item.depth       // For hierarchy indentation
                            })),
                            pagination: {
                                more: data.pagination.more
                            }
                        };
                    }
                },
                templateResult: formatOption,   // Custom template for options in the dropdown
                templateSelection: formatSelection, // Custom template for selected value
                escapeMarkup: function (markup) {
                    return markup;
                }
            });

            $this.select2("open");
        }
    });
   

    $('#ReceiptNumbers').select2({
        closeOnSelect: false
    });

    $('#divLoading').hide();

    $("#PaymentCycleId").select2();
    $("#ReceiptId").select2();
    $("#PurchaseOrderId").select2();
   /* $(".ItemDescription").select2();*/
    $(".UOMforCustomerAndVendor").select2();

    $("#PaymentCycleId").on("select2:open", function () {
        var selectElement = $(this).get(0);
        focusedInput = selectElement;
    });

    $("#PurchaseOrderId").on("select2:open", function () {
        var selectElement = $(this).get(0);
        focusedInput = selectElement;
    });

    //$(".ItemDescription").on("select2:open", function () {
    //    var selectElement = $(this).get(0);
    //    focusedInput = selectElement;
    //});

    $(".UOMforCustomerAndVendor").on("select2:open", function () {
        var selectElement = $(this).get(0);
        focusedInput = selectElement;
    });

    if ($("#PaymentCycleText").val() != '' && $("#PaymentCycleText").val() != undefined) {
        select2_search($("#PaymentCycleId"), $("#PaymentCycleText").val())
    }

    

    //var fileName = $("#InvoiceFileName").val();
    //if (fileName != undefined && fileName != '') {
    //    var _url = '/Bills/GetAllTextBoundings';
    //    $.ajax({
    //        url: _url,
    //        type: 'GET',
    //        data: { ImagePath: fileName },
    //        success: function (result) {
    //            $("#InvDetail").css("height", result.height);
    //            $("#InvDetail").css("width", result.width);

    //            if (result.data != undefined && result.data != null) {
    //                if (result.data.length > 0) {
    //                    for (var i = 0; i < result.data.length; i++) {
    //                        var previousWord = null;

    //                        if (i > 0)
    //                            previousWord = result.data[i - 1];

    //                        generateLabeledWords(result.data[i], previousWord, i);
    //                    }

    //                    bindDraggable();
    //                }
    //            }
    //        },
    //        error: function (jqXHR) {
    //        },
    //        complete: function (jqXHR, status) {
    //        }
    //    });
    //}

    $('.datetimepicker1').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });
    $('.datetimepicker2').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY'
    });

    if ($('#SalesTaxIdValue').val() == '') {
        $('#SalesTaxId').val('');
    }

    $('.datetimepickerReceivedDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
    });

    if ($("#tblItems #tblItemsBody tr").lenght > 0) {

        CalculateDiscount();
    }
    $(document).on("change", "#DiscountType", function (e) {
        CalculateDiscount();
    });
    $(document).on("blur", "#Discount", function (e) {
        CalculateDiscount();
    });

    $(document).on("change", "#AccountId", function (e) {
        var _url = '/EquipmentGLCode/AccountDetailDdl?accountTypeId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#AccountDetailTypeId").empty();
                    $("#AccountDetailTypeId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#AccountDetailTypeId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
                toastr.error("Server get error response.", "Error");
            }
        });

    });

    $('input[name="IsTruckCode"]').change(function () {
        if ($(this).val() === "True") {
            $('#IsTruckCodeTrue').parent('label').addClass('active');
            $('#IsTruckCodeFalse').parent('label').removeClass('active');
        } else {
            $('#IsTruckCodeFalse').parent('label').addClass('active');
            $('#IsTruckCodeTrue').parent('label').removeClass('active');
        }
    });

    var currentGLCodeElement;
    var currentItemCodeElement;

    $(document).on("change", ".GLCode", function (e) {
        currentGLCodeElement = this;
        var glCodeId = $(this).val();
        if (glCodeId != undefined && glCodeId == "-1") {
            $("#GlCodeSideModal").modal('show');
            var _url = '/Bills/AddGLCode';
            $.ajax({
                url: _url,
                type: 'POST',
                success: function (result) {
                    $("#GlCodeSideModal").modal('show');
                    $("#GlCodeSideModal .modal-title").html("Add Gl Code");
                    $("#dvglcodehtml").html(result);
                    $("#AccountId").select2();
                    $("#AccountDetailTypeId").select2();
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
    });

    $(document).on("change", "#tblItems .ItemDescription", function (e) {
        currentItemCodeElement = this;
    });

    $(document).on("submit", "#formItemCodes", function (e) {
        if ($("#formItemCodes #ListOfGLCodeBillable").val() != undefined && $("#formItemCodes #ListOfGLCodeNonBillable").val() != undefined) {
            toastr.error("Please select any one GL Code!", "Error");
            return false;
        }

        var itemCategory = $("#formItemCodes #ItemCategoryId option:selected").text();
        if (itemCategory == 'Employee') {
            $('#formItemCodes .ItemDescription').val($('#formItemCodes .ItemDescriptionTitle').val());
        }
        else {
            $('#formItemCodes .ItemDescription').val($('#formItemCodes .ItemDescription').val());
        }
        ItemCodesalidation();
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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#GlCodeSideModal #ItemDescription").val() + " </option>";
                    $("#GlCodeSideModal #ItemDescription").val('');
                    $("#GlCodeSideModal").modal('hide');
                    $(currentItemCodeElement).closest('tr').find('.ItemDescription').append(optionAddhtml);
                    if (parseInt($("#Id").val()) > 0)
                        $("#CustomerId").val(res.Data);
                    else {
                        /* var lastVal = $('#CustomerId option:last').text().trim();*/
                        var lastVal = $(currentItemCodeElement).closest('tr').find('.ItemDescription option:last').text().trim();
                        /*$("#CustomerId option:contains(" + lastVal + ")").attr('selected', 'selected');*/
                        $(currentItemCodeElement).closest('tr').find(".ItemDescription option:contains(" + lastVal + ")").attr('selected', 'selected');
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

    var newGlCodeOptions = [];
    $(document).on("submit", "#formEquipmentGLCode", function (e) {
        EquipmentGLCodeValidation();
        var lastValPc = $("#GlCodeSideModal #GLName").val();
        if (newGlCodeOptions.includes(lastValPc)) {
            toastr.info("GL Code already exist!", "Validation");
            return false;
        }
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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#GlCodeSideModal #GLName").val() + " </option>";
                    $("#GlCodeSideModal #GLName").val('');
                    $("#GlCodeSideModal").modal('hide');
                    $(currentGLCodeElement).closest('tr').find('.GLCode').append(optionAddhtml);
                    if (parseInt($("#Id").val()) > 0)
                        $("#CustomerId").val(res.Data);
                    else {
                        /* var lastVal = $('#CustomerId option:last').text().trim();*/
                        var lastVal = $(currentGLCodeElement).closest('tr').find('.GLCode option:last').text().trim();
                        newGlCodeOptions.push(lastVal);
                        /*$("#CustomerId option:contains(" + lastVal + ")").attr('selected', 'selected');*/
                        $(currentGLCodeElement).closest('tr').find(".GLCode option:contains(" + lastVal + ")").attr('selected', 'selected');
                    }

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

    $(document).on("change", "#formBillSave #PaymentCycleId", function (e) {

        var paymentTerm = $(this).val();
        if (paymentTerm != undefined && paymentTerm == "-1") {
            var vendorId = $("#VendorId").val();
            var _url = '/ManageVendor/AddPaymentTerm';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { vendorId: vendorId },
                success: function (result) {
                    $("#PaymentTermPopUp").modal('show');
                    $("#PaymentTermPopUp .modal-title").html("Add Payment Term");
                    $("#PaymentTermPopUp .modal-body").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
        else {
            //var selectedText = $("#PaymentCycleId :selected").text();
            //$("#Terms").val(selectedText)

            var termId = $("#PaymentCycleId").val();
            if (termId == undefined || termId == '') {
                //var duedate = new Date();
                //var dueDateValue = (duedate.getMonth() + 1) + "/" + duedate.getDate() + "/" + duedate.getFullYear();
                //$("#DueDate").val(dueDateValue || "");
                $("#Terms").val(0);
                return;
            }

            var _url = '/PurchaseOrder/GetNetDueById';
            $.ajax({
                url: _url,
                type: 'GET',
                data: { id: termId },
                success: function (res) {
                    if (res.Code == 200 && res.Data != null) {

                        var invoiceDate = $('#InvoiceDate').val();
                        if (invoiceDate != undefined && invoiceDate != '') {
                            // Parse the date into a Date object
                            var duedate = new Date(invoiceDate);
                            var daysToAdd = res.Data;
                            $("#Terms").val(daysToAdd);

                            // Add the days
                            duedate.setDate(duedate.getDate() + daysToAdd);
                            var dueDateValue = (duedate.getMonth() + 1) + "/" + duedate.getDate() + "/" + duedate.getFullYear();
                            var parts = dueDateValue.split('/');
                            var month = parts[0].padStart(2, '0');    // Ensure day has 2 digits
                            var day = parts[1].padStart(2, '0');
                            var year = parts[2];

                            var formattedDueDate = `${month}/${day}/${year}`;

                            var todaydDate = new Date();
                            var todayedueDateValue = (todaydDate.getMonth() + 1) + "/" + todaydDate.getDate() + "/" + todaydDate.getFullYear();
                            var parts = todayedueDateValue.split('/');
                            var montht = parts[0].padStart(2, '0');    // Ensure day has 2 digits
                            var dayt = parts[1].padStart(2, '0');
                            var yeart = parts[2];

                            var formattedDueDatetoday = `${montht}/${dayt}/${yeart}`;

                            $("#DueDate").val(formattedDueDate || formattedDueDatetoday);

                            if ($("#ReceiptId").val() != '') {

                                $("#tblItems tbody tr").each(function () {
                                    var serviceStartDateValue = $(this).closest('tr').find(".ServiceStartDate").val();
                                    if (serviceStartDateValue != '') {
                                        var ServiceStartDate = new Date(serviceStartDateValue);
                                        ServiceStartDate.setDate(ServiceStartDate.getDate() + daysToAdd);

                                        var endDateValue = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                                        var parts = endDateValue.split('/');
                                        var month = parts[0].padStart(2, '0');    // Ensure day has 2 digits
                                        var day = parts[1].padStart(2, '0');
                                        var year = parts[2];

                                        var formattedEndDate = `${month}/${day}/${year}`;

                                        $(this).closest('tr').find(".ServiceEndDate").val(formattedEndDate);
                                    }

                                });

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
    });

    //on blur & drop combined code
    $(document).on("blur drop", "#InvoiceDate", function (e) {
        if ($(this).val() == '')
            return;

        if ($("#PaymentCycleId").val() == '') {
            toastr.info("Please select terms.", "Info");
            $(this).val('');
            return;
        }

        var paymentTerms = $("#Terms").val() ? parseInt($("#Terms").val()) : 0;
        
        var invoicedate = $(this).val();

        var duedate = new Date(invoicedate);

        // Add the days
        duedate.setDate(duedate.getDate() + paymentTerms);
        var dueDateValue = (duedate.getMonth() + 1) + "/" + duedate.getDate() + "/" + duedate.getFullYear();
        var parts = dueDateValue.split('/');
        var month = parts[0].padStart(2, '0');    // Ensure day has 2 digits
        var day = parts[1].padStart(2, '0');
        var year = parts[2];

        var formattedDueDate = `${month}/${day}/${year}`;
        $("#DueDate").val(formattedDueDate);

    });

    var newPaymentTermOptions = [];

    $(document).on("submit", "#PaymentTermPopUp #formAddPaymentTerm", function (e) {
        PaymentTermValidation();

        var lastValPc = $("#PaymentTermPopUp #PaymentTermName").val();
        if (parseInt($("#formBillSave #VendorId").val()) == 0 && newPaymentTermOptions.includes(lastValPc)) {
            toastr.info("Payment Term already exist!", "Validation");
            return false;
        }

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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#PaymentTermPopUp #PaymentTermName").val() + " </option>";
                    $("#PaymentTermPopUp #PaymentTermName").val('');
                    $("#PaymentTermPopUp").modal('hide');
                    $("#formBillSave #PaymentCycleId").append(optionAddhtml);
                    if (parseInt($("#VendorId").val()) > 0) {
                        $("#formBillSave #PaymentCycleId").val(res.Data);
                        var selectedText = $("#PaymentCycleId :selected").text();
                        $("#Terms").val(selectedText)
                    }
                    else {
                        var lastVal = $('#formBillSave #PaymentCycleId option:last').text().trim();
                        newPaymentTermOptions.push(lastVal);
                        $("#formBillSave #PaymentCycleId option:contains(" + lastVal + ")").attr('selected', 'selected');
                        var selectedText = $("#PaymentCycleId :selected").text();
                        $("#Terms").val(selectedText)
                    }
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    //Vendor Detail Get
    $(document).on("drop", "#VendorName", function (e) {
        if ($(this).val() == '')
            return;
        var fileName = $("#InvoiceFileName").val();
        var vendorName = $(this).val();
        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { vendorName: vendorName, imagePath: fileName },
            url: '/Bills/GetVendorDetail',
            success: function (response) {

                $("#VendorId").val(response.Data.VendorId);
                $("#InvoiceNo").val(response.Data.InvoiceNo);
                $("#BillingAddress").val(response.Data.BillingAddress);
                $("#Description").val(response.Data.Description);

                var InvoiceDate = new Date(response.Data.InvoiceDate)
                var InvoiceDatef = (InvoiceDate.getMonth() + 1) + "/" + InvoiceDate.getDate() + "/" + InvoiceDate.getFullYear();
                $("#InvoiceDate").val(InvoiceDatef);
                var DueDate = new Date(response.Data.DueDate)
                var DueDatef = (DueDate.getMonth() + 1) + "/" + DueDate.getDate() + "/" + DueDate.getFullYear();
                $("#DueDate").val(DueDatef);

                $('#PaymentCycleId').empty();
                $('#PaymentCycleId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPaymentCycle.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPaymentCycle.length; i++) {
                        $('#PaymentCycleId').append("<option value='" + response.Data.ListOfPaymentCycle[i].Value + "'>" + response.Data.ListOfPaymentCycle[i].Text + "</option>");
                    }
                }

                $('#PurchaseOrderId').empty();
                $('#PurchaseOrderId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPurchaseNo.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPurchaseNo.length; i++) {
                        $('#PurchaseOrderId').append("<option value='" + response.Data.ListOfPurchaseNo[i].Value + "'>" + response.Data.ListOfPurchaseNo[i].Text + "</option>");
                    }
                }

                $('#SalesTaxId').empty();
                $('#SalesTaxId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfSalesTax.length > 0) {
                    for (var i = 0; i < response.Data.ListOfSalesTax.length; i++) {
                        $('#SalesTaxId').append("<option value='" + response.Data.ListOfSalesTax[i].Value + "'>" + response.Data.ListOfSalesTax[i].Text + "</option>");
                    }
                }

                $('#DiscountType').empty();
                $('#DiscountType').append("<option value>-- Select --</option>");
                if (response.Data.ListOfDiscountType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfDiscountType.length; i++) {
                        $('#DiscountType').append("<option value='" + response.Data.ListOfDiscountType[i].Value + "'>" + response.Data.ListOfDiscountType[i].Text + "</option>");
                    }
                }
            }
        });
    });

    $(document).on("blur", "#formBillSave #VendorName", function (e) {
        if ($(this).val() == '')
            return;
        var fileName = $("#InvoiceFileName").val();
        var vendorName = $(this).val();
        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { vendorName: vendorName, imagePath: fileName },
            url: '/Bills/GetVendorDetail',
            success: function (response) {

                $("#VendorId").val(response.Data.VendorId);
                $("#InvoiceNo").val(response.Data.InvoiceNo);
                $("#BillingAddress").val(response.Data.BillingAddress);
                $("#Description").val(response.Data.Description);

                var InvoiceDate = new Date(response.Data.InvoiceDate)
                var InvoiceDatef = (InvoiceDate.getMonth() + 1) + "/" + InvoiceDate.getDate() + "/" + InvoiceDate.getFullYear();
                $("#InvoiceDate").val(InvoiceDatef);
                var DueDate = new Date(response.Data.DueDate)
                var DueDatef = (DueDate.getMonth() + 1) + "/" + DueDate.getDate() + "/" + DueDate.getFullYear();
                $("#DueDate").val(DueDatef);


                $('#PaymentCycleId').empty();
                $('#PaymentCycleId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPaymentCycle.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPaymentCycle.length; i++) {
                        $('#PaymentCycleId').append("<option value='" + response.Data.ListOfPaymentCycle[i].Value + "'>" + response.Data.ListOfPaymentCycle[i].Text + "</option>");
                    }
                }

                $('#PurchaseOrderId').empty();
                $('#PurchaseOrderId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfPurchaseNo.length > 0) {
                    for (var i = 0; i < response.Data.ListOfPurchaseNo.length; i++) {
                        $('#PurchaseOrderId').append("<option value='" + response.Data.ListOfPurchaseNo[i].Value + "'>" + response.Data.ListOfPurchaseNo[i].Text + "</option>");
                    }
                }


                $('#SalesTaxId').empty();
                $('#SalesTaxId').append("<option value>-- Select --</option>");
                if (response.Data.ListOfSalesTax.length > 0) {
                    for (var i = 0; i < response.Data.ListOfSalesTax.length; i++) {
                        $('#SalesTaxId').append("<option value='" + response.Data.ListOfSalesTax[i].Value + "'>" + response.Data.ListOfSalesTax[i].Text + "</option>");
                    }
                }

                $('#DiscountType').empty();
                $('#DiscountType').append("<option value>-- Select --</option>");
                if (response.Data.ListOfDiscountType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfDiscountType.length; i++) {
                        $('#DiscountType').append("<option value='" + response.Data.ListOfDiscountType[i].Value + "'>" + response.Data.ListOfDiscountType[i].Text + "</option>");
                    }
                }
            }
        });
    });


    $(document).on("change", "#ReceiptId", function (e) {

        if ($(this).val() == '') {
            return;
        }

        if ($("#PaymentCycleId").val() == '') {
            toastr.info("Please select terms.", "Info");
            $(this).val('');
            return;
        }

        //var term = $("#PaymentCycleId :selected").text();
        //var regex = /\d+/;
        //var paymentTerms = term.match(regex)


        var paymentTerms = $("#PaymentCycleId").val();


        var Id = $(this).val();
        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { receiptId: Id, termId: paymentTerms },
            url: '/PurchaseOrder/GetRecieptServiceDate',
            success: function (res) {
                $("#tblItems tbody tr").each(function () {
                    var ItemCodeId = $(this).closest('tr').find(".ItemDescription").val();

                    if ($.inArray(ItemCodeId.toLowerCase(), res.Data[0].ItemCodeIds) != -1) {
                        var ServiceStartDate = new Date(res.Data[0].ServiceStartDate)
                        var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                        $(this).closest('tr').find(".ServiceStartDate").val(ServiceDate);

                        var ServiceEndDate = new Date(res.Data[0].ServiceEndDate)
                        var ServiceEnd = (ServiceEndDate.getMonth() + 1) + "/" + ServiceEndDate.getDate() + "/" + ServiceEndDate.getFullYear();
                        $(this).closest('tr').find(".ServiceEndDate").val(ServiceEnd);
                    }
                    else {
                        $(this).closest('tr').find(".ServiceStartDate").val('');
                        $(this).closest('tr').find(".ServiceEndDate").val('');
                    }
                });
            }
        });

    });

    $(document).on("drop", ".ServiceStartDate", function (e) {
        if ($(this).val() == '')
            return;

        var that = this;

        if ($("#PaymentCycleId").val() == '') {
            toastr.info("Please select terms.", "Info");
            $(this).val('');
            return;
        }

        //var term = $("#PaymentCycleId :selected").text();
        //var regex = /\d+/;
        //var paymentTerms = term.match(regex)

        var paymentTerms = $("#Terms").val() ? parseInt($("#Terms").val()) : 0;

        var serviceDate = $(this).val();

        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { serviceDate: serviceDate, Term: paymentTerms },
            url: '/PurchaseOrder/GetServiceEndDate',
            success: function (res) {
                var ServiceStartDate = new Date(res.data)
                var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                $(that).closest('tr').find('.ServiceEndDate').val(ServiceDate);
            }
        });

    });

    $(document).on("drop", ".txtquantity , .unitPrice", function (e) {
        TotalCaluculation(this);
    });

    $(document).on("change", ".ServiceStartDate", function (e) {
        if ($(this).val() == '')
            return;

        var that = this;

        if ($("#PaymentCycleId").val() == '') {
            toastr.info("Please select terms.", "Info");
            $(this).val('');
            return;
        }

        //var term = $("#PaymentCycleId :selected").text();
        //var regex = /\d+/;
        //var paymentTerms = term.match(regex)

        var paymentTerms = $("#Terms").val() ? parseInt($("#Terms").val()) : 0;

        var serviceDate = $(this).val();

        $.ajax({
            type: "GET",
            traditional: true,
            async: true,
            data: { serviceDate: serviceDate, Term: paymentTerms },
            url: '/PurchaseOrder/GetServiceEndDate',
            success: function (res) {
                var ServiceStartDate = new Date(res.data)
                var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                $(that).closest('tr').find('.ServiceEndDate').val(ServiceDate);
            }
        });

    });

    $(document).on("click", "#AddSalesTaxPopUp .close, #AddSalesTaxPopUp #btnCancel", function (e) {
        if ($('#SalesTaxIdValue').val() == '') {
            $('#SalesTaxId').val('');
        }
        else {
            $('#SalesTaxId').val($('#SalesTaxIdValue').val());
        }
    });

    $(document).on("change", "#PurchaseOrderId", function (e) {
        if ($(this).val() == '' || $(this).val() == undefined) {
            $("#ReceiptId").empty();
            $("#ReceiptId").append("<option value>-- Select --</option>");
            return;
        }
        var _url = '/Bills/FillPurchaseReciept?purchaseId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#ReceiptId").empty();
                    $("#ReceiptId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#ReceiptId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });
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
                    $('#hdnSalesTaxPercentage').text(salesTaxPercenatge.toFixed(3));
                    //$('#SalesTaxPercentage').val(salesTaxPercenatge.toFixed(2));
                    $('#hdnSalesTaxAmount').text('$ ' + salesTaxAmount.toFixed(2));
                    $('.SalesTaxAmount').val(salesTaxAmount.toFixed(2));
                    $('.SalesTaxPercentage').val(salesTaxPercenatge.toFixed(3));
                    CalculateDiscount();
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

    $("#SalesTaxId").trigger("change");
    $(document).on("submit", "#formBillSave", function (e) {
        InvoiceValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    $.each(ocrData, function (key, value) {
                        arr.push({
                            name: "MainInvoiceOcrViewModels[" + key + "].DestinationField", value: value.DestinationField
                        });
                        $.each(value.childField, function (k, v) {
                            arr.push({ name: "MainInvoiceOcrViewModels[" + key + "].ChildInvoiceOcr[" + k + "].Left", value: v.left });
                            arr.push({ name: "MainInvoiceOcrViewModels[" + key + "].ChildInvoiceOcr[" + k + "].Top", value: v.Top });
                        });
                    });

                    var saveArrayIndex = 0;
                    $('.tblPoItemQty tbody tr').each(function () {
                        var itemCodeId = $(this).find(".ItemCodeId").val();
                        var serviceStartDate = $(this).find(".ServiceStartDate").val();
                        var serviceEndDate = $(this).find(".ServiceEndDate").val();
                        arr.push({ name: "PurchaseItemDetailQtyViewModel[" + saveArrayIndex + "].ItemCodeId", value: itemCodeId });
                        arr.push({ name: "PurchaseItemDetailQtyViewModel[" + saveArrayIndex + "].ServiceStartDate", value: serviceStartDate });
                        arr.push({ name: "PurchaseItemDetailQtyViewModel[" + saveArrayIndex + "].ServiceEndDate", value: serviceEndDate });
                        saveArrayIndex++;
                    })
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "/Bills";
                    $("#FileModel #Invoices").val(null);
                    toastr.success(res.Message, "Success");
                }
                else if (res.Code == 208) {
                    toastr.info(res.Message, "Info");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $("#btnAddNewItem").click(function () {

        var vendorId = $("#VendorId").val();

        if (vendorId == NaN || vendorId == '' || vendorId < 0) {
            return;
        }
        var mainDiv = "div_" + $(this).siblings('.mainDivId').val();

        /*$('#' + mainDiv + ' .PaymentCycleId').empty();*/

        if ($('#PaymentCycleId').val() == '') {
            toastr.info("Please select terms.", "Info");
            return;
        }

        //var term = $('#PaymentCycleId :selected').text();
        //var regex = /\d+/;
        //var paymentTerms = term.match(regex)

        var paymentTerms = $("#Terms").val() ? parseInt($("#Terms").val()) : 0

        var count = $('#tblItems #tblItemsBody tr').length + 1;
        var _url = '/Bills/AddNewItemInBillDetail';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { vendorId: vendorId, term: paymentTerms, count: count },
            success: function (result) {
                $('#tblItems #tblItemsBody').append(result);
                var newRow = $('#tblItems #tblItemsBody tr:last');

                newRow.find('.datetimepicker1').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY',
                    widgetPositioning: {
                        /*horizontal: 'auto',*/
                        vertical: 'bottom'
                    }
                }).on('dp.change', function (e) {
                    if ($(this).find('input').val() == '')
                        return;

                    var that = this;

                    if ($("#PaymentCycleId").val() == '') {
                        toastr.info("Please select terms.", "Info");
                        $(this).find('input').val('');
                        return;
                    }

                    //var term = $("#PaymentCycleId :selected").text();
                    //var regex = /\d+/;
                    //var paymentTerms = term.match(regex);

                    var pterms = $("#Terms").val() ? parseInt($("#Terms").val()) : 0

                    var serviceDate = $(this).find('input').val();

                    $.ajax({
                        type: "GET",
                        traditional: true,
                        async: true,
                        data: { serviceDate: serviceDate, Term: pterms },
                        url: '/PurchaseOrder/GetServiceEndDate',
                        success: function (res) {
                            var ServiceStartDate = new Date(res.data);
                            var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                            $(that).closest('tr').find('.ServiceEndDate').val(ServiceDate);
                        }
                    });
                });
                newRow.find('.datetimepicker2').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY',
                    widgetPositioning: {
                        /*horizontal: 'auto',*/
                        vertical: 'bottom'
                    }
                });

                // Initialize select2 only for the new row elements
                /*newRow.find(".ItemDescription").select2();*/
                newRow.find(".UOMforCustomerAndVendor").select2();
                newRow.find(".GLCode").select2();


                $(".form-control").droppable({
                    tolerance: 'pointer'
                });

                $(".select2").droppable({
                    tolerance: 'pointer'
                });

                document.querySelectorAll('input[type="text"],input[type="number"], textarea,select').forEach(function (input) {
                    input.addEventListener('focus', function () {
                        focusedInput = input;  // Set the currently focused input
                    });
                });

                //$(".ItemDescription").on("select2:open", function () {
                //    var selectElement = $(this).get(0);
                //    focusedInput = selectElement;
                //});


                $(".UOMforCustomerAndVendor").on("select2:open", function () {
                    var selectElement = $(this).get(0);
                    focusedInput = selectElement;
                });
                if ($('#IsUseThisExpenseDescription').is(':checked')) {
                    $(".billNote").val($("#BillDescription").val());
                    $(".billNote").prop("readonly", true);
                }
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("change", "#IsUseThisExpenseDescription", function (e) {
        // $('#IsUseThisExpenseDescription').change(function () {
        if ($(this).is(':checked')) {
            $(".billNote").val($("#BillDescription").val());
            $(".billNote").prop("readonly", true);
        }
        else {
            $(".billNote").prop("readonly", false);
        }
    });

    //var isVendorExist = $("#IsVendorExist").val();

    //if (isVendorExist == "False")
    //{
    //    var vName = $("#VendorName").val();
    //    if (confirm("This vendor doesn't exist in the system. Do you want to create a new vendor?")) {
    //        $('#divLoading').show();
    //        var _url = '/Bills/AddVendor';
    //        $.ajax({
    //            url: _url,
    //            type: 'POST',
    //            data: { vendorName: vName },
    //            success: function (result) {
    //                $("#VendorSideModal").modal('show');
    //                $("#VendorSideModal .modal-title").html("Add Vendor");
    //                $("#dvvendorhtml").html(result);

    //                if ($('#PaymentCycleIdValue').val() == '') {
    //                    $('#PaymentCycleId').val('');
    //                }
    //                $('#divLoading').hide();
    //            },
    //            error: function (jqXHR) {
    //                $('#divLoading').hide();
    //            },
    //            complete: function (jqXHR, status) {
    //                $('#divLoading').hide();
    //            }
    //        });
    //    }
    //}

    $(document).on("change", "#VendorSideModal #PaymentCycleId", function (e) {
        var paymentTerm = $(this).val();
        if (paymentTerm != undefined && paymentTerm == "-1") {
            var vendorId = $("#Id").val();
            var _url = '/ManageVendor/AddPaymentTerm';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { vendorId: vendorId },
                success: function (result) {
                    $("#PaymentTermPopUp").modal('show');
                    $("#PaymentTermPopUp .modal-title").html("Add Payment Term");
                    $("#PaymentTermPopUp .modal-body").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
    });

    var newPaymentTermOptions = [];

    $(document).on("submit", "#formAddPaymentTerm1", function (e) {
        PaymentTermValidation();

        var lastValPc = $("#PaymentTermPopUp #PaymentTermName").val();
        if (parseInt($("#VendorSideModal #Id").val()) == 0 && newPaymentTermOptions.includes(lastValPc)) {
            toastr.info("Payment Term already exist!", "Validation");
            return false;
        }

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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#PaymentTermPopUp #PaymentTermName").val() + " </option>";
                    $("#PaymentTermPopUp #PaymentTermName").val('');
                    $("#PaymentTermPopUp").modal('hide');
                    $("#VendorSideModal #PaymentCycleId").append(optionAddhtml);
                    if (parseInt($("#Id").val()) > 0) {
                        $("#VendorSideModal #PaymentCycleId").val(res.Data);
                    }
                    else {
                        var lastVal = $('#VendorSideModal #PaymentCycleId option:last').text().trim();
                        newPaymentTermOptions.push(lastVal);
                        $("#VendorSideModal #PaymentCycleId option:contains(" + lastVal + ")").attr('selected', 'selected');
                    }
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    $(document).on("submit", "#formAddVendor", function (e) {
        var selectedValPt = $('#VendorSideModal #PaymentCycleId option:selected').text();
        $("#PaymentTermSelectedOption").val(selectedValPt);
        var newPaymentTerms = newPaymentTermOptions.join("|");
        $("#NewPaymentTerms").val(newPaymentTerms);

        VendorValidation();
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
                    toastr.success(res.Message, "Success");
                    var vName = $("#VendorSideModal #formAddVendor #VendorName").val();
                    $("#VendorSideModal").modal('hide');
                    $("#formBillSave #VendorName").val(vName);
                    $("#formBillSave #VendorId").val(res.Data);
                    $("#formBillSave #VendorName").trigger('blur');
                }
                else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;

    });
   

});


function ItemCodesalidation() {
    $("#formItemCodes").validate({
        ignore: "",
        rules: {
            ItemCodeName: { required: true, maxlength: 50 },
            Status: { required: true },
            ItemCategoryId: { required: true },
            ItemDescription: { required: true },
            ItemClassId: { required: true },
            IsItAsset: { required: true },
            StockedItems: { required: true },
            IsSerialNumber: { required: true },
            GLCodeIdIncome: { required: true },
            GLCodeIdExpense: { required: true },
            SerialNumber: { maxlength: 50 },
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

    jQuery.validator.addClassRules('srlRequired', {
        required: true
    });

    jQuery.validator.addClassRules('priceSheetCatRequired', {
        required: true
    });
}

function EquipmentGLCodeValidation() {
    $("#formEquipmentGLCode").validate({
        rules: {
            GLCode: { required: true, maxlength: 100 },
            GLName: { required: true, maxlength: 250 },
            //AccountTypeId: { required: true },
            AccountId: { required: true },
            AccountDetailTypeId: { required: true }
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
function VendorValidation() {
    $("#formAddVendor").validate({
        ignore: "",
        rules: {
            VendorID: { required: true, maxlength: 100 },
            VendorName: { required: true, maxlength: 100 },
            Status: { required: true },
            Email: { required: true, email: true, maxlength: 100 },
            Password: { required: true }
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

function PaymentTermValidation() {
    $("#formAddPaymentTerm").validate({
        rules: {
            PaymentTermName: { required: true, maxlength: 200 }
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

function AddServiceDate(that) {
    if ($(that).find('i').hasClass('expand')) {
        $(that).find('i').removeClass('expand');
        $(that).find('i').addClass('fa-angle-down');
        $(that).find('i').removeClass('fa-angle-right');
        $(that).find('i').addClass('collaps');
    }
    else {
        $(that).find('i').addClass('expand');
        $(that).find('i').removeClass('fa-angle-down');
        $(that).find('i').addClass('fa-angle-right');
        $(that).find('i').removeClass('collaps');
    }
    //var text = $(that).text();
    //if (text == 'Show Items')
    //    $(that).text('Hide Items');
    //else
    //    $(that).text('Show Items');
    /*$(that).closest('.ItemQtyDetailRow').toggle();*/
    var itemCodeId = $(that).closest('tr').find('.hdnItemCodeId').val();
    var TotalQty = parseInt($(that).closest('tr').find('.txtquantity').val());
    if (TotalQty == undefined || TotalQty < 0) {
        return;
    }
    child = $(that).closest('tr').next('tr.ItemQtyDetailRow');
    $(child).find('.tblPoItemQty tbody .newRow').remove();
    var ExistingItem = $(child).find('.tblPoItemQty tbody tr').length;

    var count = TotalQty - ExistingItem;

    if (TotalQty > ExistingItem) {
        var html = '';
        for (var i = 1; i < count + 1; i++) {
            var index = i + ExistingItem;
            html += '<tr class="newRow"><input type="hidden" value=' + itemCodeId + ' class="ItemCodeId"><td>' + index + '</td><td><div class="input-group datetimepickerReceivedDate" id="datetimepickerReceivedDate"><input type="text" class="form-control ServiceStartDate" name="ServiceStartDate" id=""><div class="input - group - prepend"><a href="javascript: " class="input - group - text"><i class="far fa - calendar - alt"></i></a></div></div></td>' +
                '<td><div class="input-group datetimepickerReceivedDate" id="datetimepickerReceivedDate"><input type="text" class="form-control ServiceEndDate" name="ServiceEndDate" id="ServiceEndDate"><div class="input-group-prepend"><a href="javascript:" class="input-group-text"><i class="far fa-calendar-alt"></i></a></div></div></td></tr>';
        }
        var child = $(that).closest('tr').next('tr.ItemQtyDetailRow');
        $(child).find('.tblPoItemQty tbody').append(html);
        $('.datetimepickerReceivedDate').datetimepicker({
            useCurrent: false,
            format: 'MM/DD/YYYY',
            widgetPositioning: {
                horizontal: 'auto',
                vertical: 'bottom'
            }
        });
    }

    $(that).closest('tr').next('tr.ItemQtyDetailRow').toggle();
}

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

function GetItemDetail(that) {
    //$(that).closest('tr').find('.UOMforCustomerAndVendor').val('');
    //$(that).closest('tr').find('.unitPrice').val(0.00);
    //$(that).closest('tr').find('.ttl').val(0.00);
    $(that).closest('tr').find('.taxPercentage').val(0.00);

    var itemCodeId = $(that).val();
    if (itemCodeId == undefined || itemCodeId == '') {
        return;
    }
    else if (itemCodeId == "-1") {
        currentItemCodeElement = that;
        $("#GlCodeSideModal").modal('show');
        var _url = '/Bills/AddItemCode';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $("#GlCodeSideModal").modal('show');
                $("#GlCodeSideModal .modal-title").html("Add Item Code");
                $("#dvglcodehtml").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
    else {
        var selectedText = $(that).closest('tr').find(".ItemDescription :selected").text();
        $(that).closest('tr').find('.hdnItemCodeName').val(selectedText);
        var vendorId = $("#VendorId").val();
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
                $(that).closest('tr').find('.GLCode').val(res.Data.GlCodeId.toUpperCase()).trigger('change');
                if (!$('#IsUseThisExpenseDescription').is(':checked')) {
                    $(that).closest('tr').find(".billNote").val(selectedText);
                }
                /*TotalCalculation(that);*/
            },
            error: function (e) {
            }
        });
    }
}

function GetItemRates(that) {
    var Id = $(that).val();
    var ItemCodeId = $(that).closest('tr').find('.ItemDescription').val();
    var vendorId = $("#VendorId").val();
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

function InvoiceValidation() {
    $("#formBillSave").validate({
        rules: {
            PaymentCycleId: { required: true },
            InvoiceDate: { required: true },
            InvoiceNo: { required: true },
            PurchaseOrderId: { required: true },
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

    //jQuery.validator.addClassRules('ServiceStartDate', {
    //    required: true
    //});

    //jQuery.validator.addClassRules('ServiceEndDate', {
    //    required: true
    //});

    //jQuery.validator.addClassRules('ItemDescription', {
    //    required: true
    //});

    //jQuery.validator.addClassRules('UOMforCustomerAndVendor', {
    //    required: true
    //});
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

function RemoveRow(that) {
    $(that).closest('tr').remove();
    TotalCaluculation(that);
};


function TotalCaluculation(that) {

    var quantity = parseFloat($(that).closest('tr').find('.txtquantity').val());
    var unitPrice = parseFloat($(that).closest('tr').find('.UnitPrice').val());
    var totalvalue = parseFloat($(that).closest('tr').find('.ttl').val());
    totalvalue = isNaN(totalvalue) ? 0 : totalvalue;
    var ttl = 0;
    //if (quantity > 0 && unitPrice > 0) {
    //    ttl = (quantity * unitPrice);
    //    $(that).closest('tr').find('.ttl').val((ttl).toFixed(2));
    /*$(that).closest('tr').find('.hdnTotal').val((ttl).toFixed(2));*/
    $(that).closest('tr').find('.hdnTotal').val((totalvalue).toFixed(2));
   // }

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

function generateLabeledWords(currentWord, previousWord, index) {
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
}


function SetGlCodeValue(that) {
    var glCodeId = $(that).val();
    $(that).closest('tr').find(".clsGlCode").val(glCodeId);

    var _url = '/PurchaseOrder/SetItemNameUsingGLCode';
    $.ajax({
        url: _url,
        type: 'GET',
        data: { glCodeId: glCodeId },
        success: function (result) {
            if (result != undefined && result != null && result.id != null) {
                var option = new Option(result.text, result.id, true, true);
                $('#ItemCodeId').append(option).trigger('change');
                $('#ItemCodeId').val(result.id);
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

//for glcode lazy loading use
function buildHierarchy(items) {
    const itemMap = new Map();
    // Initialize all items in a map
    items.forEach(item => {
        itemMap.set(item.Id, {
            id: item.Id,
            text: `${item.GLCode} - ${item.GLName}`,
            parentInfo: item.ParentId && item.ParentId != '00000000-0000-0000-0000-000000000000' ? `Sub of ${item.ParentGLCode} - ${item.ParentGLName}` : item.AccountType,
            parentId: item.ParentId,
            depth: 0, // Default depth
            children: []
        });
    });

    // Build hierarchy relationships and assign depth
    const roots = [];
    itemMap.forEach(item => {
        if (item.parentId) {
            const parent = itemMap.get(item.parentId);
            if (parent) {
                parent.children.push(item);
                item.depth = parent.depth + 1; // Set depth based on parent
            } else {
                roots.push(item);
            }
        } else {
            roots.push(item);
        }
    });

    // Flatten hierarchy for Select2 while preserving visual structure
    const flattened = [];
    const processNode = (node) => {
        flattened.push(node); // Add the current node
        node.children.forEach(child => processNode(child)); // Process children recursively
    };

    roots.forEach(root => processNode(root));
    return flattened;
}

//for glcode lazy loading use
function formatOption(option) {
    if (!option.id) {
        return option.text; // Handle placeholder or default text
    }

    const depth = option.depth || 0; // Get depth for indentation
    const parentLabel = option.parentInfo || "N/A";

    return $(`
        <div style="display: flex; justify-content: space-between; padding-left: ${depth * 20}px;">
            <span>${option.text}</span>
            <span style="color: #666; font-size: 12px;">${parentLabel}</span>
        </div>
    `);
}

//for glcode lazy loading use
function formatSelection(option) {
    return option.text.trim();
}