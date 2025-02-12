let fileQueue = [];
let currentIndex = 0;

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

// Custom template for selected value
function formatSelection(option) {
    return option.text.trim();
}

function buildHierarchy(items) {
    const itemMap = new Map();

    // Initialize all items in a map
    items.forEach(item => {
        itemMap.set(item.Id, {
            id: item.Id,
            text: `${item.GLCode} - ${item.GLName}`,
            parentInfo: item.ParentId && item.ParentId!='00000000-0000-0000-0000-000000000000' ? `Sub of ${item.ParentGLCode} - ${item.ParentGLName}` : item.AccountType,
            parentId:item.ParentId,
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
            } else
            {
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

function formatSelectionITEM(item) {
    // Customize how selected item appears
    if (!item.id) {
        return item.text; // For the placeholder
    }
    const category = item.category ? ` (${item.category})` : '';
    return `${item.text}${category}`;
}

$(document).ready(function () {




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

    const bar = document.querySelector('.split__bar');
    const left = document.querySelector('.split__left');
    let mouse_is_down = false;

    const dragArea = document.getElementById('dropArea');
    const fileInput = document.getElementById('fileInput');

    if (dragArea != null && $("#dropArea").length > 0) {
        dragArea.addEventListener('dragover', (event) => {
            event.preventDefault();
            dragArea.classList.add('drag-over');
        });

        dragArea.addEventListener('dragleave', () => {
            dragArea.classList.remove('drag-over');
        });

        dragArea.addEventListener('drop', (event) => {
            event.preventDefault();
            dragArea.classList.remove('drag-over');
            const files = event.dataTransfer.files;
            addFilesToQueue(files);
        });

        fileInput.addEventListener('change', () => {
            const files = fileInput.files;
            addFilesToQueue(files);
        });

        fileInput.addEventListener('click', () => fileInput.click());
    }

    // Function to add files to the queue
    function addFilesToQueue(files) {
        for (let file of files) {
            if (file.type === 'application/pdf') {
                fileQueue.push(file);
            } else {
                alert('Only PDF files are allowed.');
            }
        }
        if (fileQueue.length > 0) {
            uploadFiles();
        }
    }

    bar.addEventListener('mousedown', (e) => {
        mouse_is_down = true;
    })

    document.addEventListener('mousemove', (e) => {
        if (!mouse_is_down) return;

        left.style.width = `${e.clientX}px`;
    })

    document.addEventListener('mouseup', () => {
        mouse_is_down = false;
    })

    $('#ReceiptNumbers').select2({
        closeOnSelect: false
    });

    $('.split__left h6:first').addClass('selected-item');

    $("#PaymentCycleId").select2();
    ////$(".ItemDescription").select2();

    $("#PaymentCycleId").on("select2:open", function () {
        var selectElement = $(this).get(0);
        focusedInput = selectElement;
    });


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

    ////$('.ItemDescription').select2({
    ////    placeholder: "-- Select --",
    ////    ajax: {
    ////        url: '/PurchaseOrder/GetItems',
    ////        dataType: 'json',
    ////        delay: 250,
    ////        data: function (params) {
    ////            return {
    ////                searchTerm: params.term,
    ////                page: params.page || 1
    ////            };
    ////        },
    ////        processResults: function (data) {
    ////            return {
    ////                results: data.results,
    ////                pagination: {
    ////                    more: data.pagination.more
    ////                }
    ////            };
    ////        }
    ////    },
    ////    minimumInputLength: 0,
    ////    width: 'resolve',
    ////    dropdownParent: $('#dropdown-container'),
    ////    templateResult: function (item) {
    ////        // Customize how results appear in the dropdown
    ////        if (!item.id) {
    ////            return item.text; // For the placeholder
    ////        }
    ////        const category = item.category ? item.category : ''; // Show blank if category is null
    ////        return $(
    ////            `<div style="display: flex; justify-content: space-between;">
    ////                    <span>${item.text}</span>
    ////                    <small class="text-muted">${category}</small>
    ////                </div>`
    ////        );
    ////    },
    ////    templateSelection: function (item) {
    ////        // Customize how selected item appears
    ////        if (!item.id) {
    ////            return item.text; // For the placeholder
    ////        }
    ////        const category = item.category ? ` (${item.category})` : '';
    ////        return `${item.text}${category}`;
    ////    }
    ////});

    $(".UOMforCustomerAndVendor").select2();

    if ($("#PaymentCycleText").val() != '' && $("#PaymentCycleText").val() != undefined) {
        select2_search($("#PaymentCycleId"), $("#PaymentCycleText").val())
    }
    var fileName = $("#InvoiceFileName").val();
    if (fileName != undefined && fileName != '') {
        var _url = '/PurchaseOrder/GetAllTextBoundings';
        $.ajax({
            url: _url,
            type: 'GET',
            data: { ImagePath: fileName },
            success: function (result) {
                $("#InvDetail").css("height", result.height);
                $("#InvDetail").css("width", result.width);

                if (result.data != undefined && result.data != null) {
                    if (result.data.length > 0) {
                        for (var i = 0; i < result.data.length; i++) {
                            var previousWord = null;

                            if (i > 0)
                                previousWord = result.data[i - 1];

                            generateLabeledWords(result.data[i], previousWord, i);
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

    $('.datetimepicker1').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            /*horizontal: 'auto',*/
            vertical: 'bottom'
        }
    });
    $('.datetimepicker2').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            /*horizontal: 'auto',*/
            vertical: 'bottom'
        }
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
    CalculateDiscount();
    $(document).on("change", "#DiscountType", function (e) {
        CalculateDiscount();
    });
    $(document).on("blur", "#Discount", function (e) {
        CalculateDiscount();
    });

    $(document).on("change", "#PaymentCycleId", function (e) {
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


    });

    $(document).on("change", "#ReceiptId", function (e) {
        if ($(this).val() == '') {
            return;
        }

        //If not load if populate through file
        //var isPopUsingFile = $("#hdnIsPopulateThroughFile").val();
        //if (isPopUsingFile != undefined && isPopUsingFile == 'true') {
        //    return;
        //}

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
            //url: '/PurchaseOrder/GetRecieptServiceDate', //old code
            url: '/PurchaseOrder/GetReceiptDetailForPOBillLines',
            success: function (res) {

                if (res.Data != null && res.Data.POReceiptItemDetails != null) {

                    $("#tblItems tbody").html('');

                    var rowIndex = 1;
                    res.Data.POReceiptItemDetails.forEach(item => {

                        var ServiceStartDate = new Date(item.ServiceStartDate)
                        var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                        var ServiceEndDate = new Date(item.ServiceEndDate)
                        var ServiceEnd = (ServiceEndDate.getMonth() + 1) + "/" + ServiceEndDate.getDate() + "/" + ServiceEndDate.getFullYear();

                        // Create a new table row
                        let rowHtml = `
                                    <tr class="data-item">
                                        <td id="RowIndex" style="text-align:right" width="5%">
                                            ${rowIndex++}
                                        </td>
                                        <td width="8%">
                                            <div class="form-group item">
                                                <select style="min-width:500px" id="ItemCodeId" class="form-control ItemCodeId ItemDescription" name="ItemCodeId" onchange="GetItemDetail(this)" controlname="Item Code">
                                                    <option value="">-- Select --</option>
                                                    ${item.ItemCodeId && item.ItemCodeName ? `<option selected value="${item.ItemCodeId}">${item.ItemCodeName}</option>` : ""}
                                                </select>
                                            </div>
                                        </td>
                                        <td style="text-align:left" width="6%">
                                            <div class="form-group position-relative">
                                                <div class="input-group datetimepicker1 StartDate" id="datetimepicker1" style = "width:140px;">
                                                    <input type="text" class="form-control ServiceStartDate" value="${ServiceDate || ""}"  controlname="Service Start Date" />
                                                    <div class="input-group-prepend">
                                                        <a href="javascript:" class="input-group-text"><i class="far fa-calendar-alt"></i></a>
                                                    </div>
                                                </div>
                                            </div>
                                        </td>
                                        <td width="6%">
                                            <div class="form-group position-relative">
                                                <div class="input-group datetimepicker2" id="datetimepicker2" style = "width:140px;">
                                                    <input type="text" class="form-control ServiceEndDate" value="${ServiceEnd || ""}"  controlname="Service End Date"  />
                                                    <div class="input-group-prepend">
                                                        <a href="javascript:" class="input-group-text"><i class="far fa-calendar-alt"></i></a>
                                                    </div>
                                                </div>
                                            </div>
                                        </td>
                                        <td width="12%">
                                            <div class="form-group item">
                                                <select style="min-width:400px" id="GlCodeId" class="form-control GLCodeId" name="GlCodeId" onchange="SetGlCodeValue(this)">
                                                    <option value="">-- Select --</option>
                                                    ${item.GLCodeId ? `<option selected value="${item.GLCodeId}">${item.GLCode} - ${item.GLName}</option>` : ""}
                                                </select>
                                            </div>
                                        </td>
                                        <td width="6%" style="text-align:right">
                                            <input type="text" class="form-control text-right ttl" value="${item.Total != null && item.Total != '' ? item.Total.toFixed(2) : ''}" controlname="Total" style = "width:150px;"  onblur = "TotalCaluculation(this)" />
                                        </td>
                                        <td width="15%" style="text-align:left">
                                            <input type="text" class="form-control billNote" value="${item.Note || ""}" controlname="Note" style="width:300px;" />
                                        </td>
                                        <td width="6%" style="text-align:left">
                                            <select class="form-control branchLoc" style = "min-width:200px;" >
                                                <option value="">-- Select --</option>
                                            </select>
                                        </td>
                                        <td width="6%" style="text-align:left">
                                                <select class="form-control customer" style = "min-width:200px;">
                                                    <option value="">-- Select --</option>
                                                </select>
                                            </td>
                                            <td width="6%" style="text-align:left">
                                                <select class="form-control itemclass" style = "min-width:200px;">
                                                    <option value="">-- Select --</option>
                                                </select>
                                            </td>
                                            <td width="6%" style="text-align:left">
                                                <input type="checkbox" class="form-control IsBillable" ${item.IsBillable ? 'checked' : ''} />
                                            </td>
                                        <td width="6%" class="text-center">
                                            <a href="javascript:void(0)" onclick="RemoveRow(this)" class="grid-icon"><i class="far fa-trash-alt"></i></a>
                                        </td>
                                         <input type="hidden" class="hdnItemCodeId" value="${item.ItemCodeId}" />
                                            <input type="hidden" class="hdnItemCodeName" value="${item.ItemDescription}" />
                                            <input type="hidden" class="hdnUOMforCustomerAndVendorId" value="${item.UOMforCustomerAndVendorId}"/>
                                            <input type="hidden" class="hdnUOMName" value="${item.UOMName}" />
                                            <input type="hidden" class="UnitPrice" value="${item.UnitPrice}" />
                                            <input type="hidden" class="hdnQuantity" value="${item.Quantity}" />
                                            <input type="hidden" class="hdnTotal"  value="${item.Total}" />
                                            <input type="hidden" class="hdnTaxPercentage" value="${item.TaxPercentage}" />
                                            <input type="hidden" class="hdnTax"  value="${item.Tax}" />
                                            <input type="hidden" class="hdnItemCode" value="${item.ItemCode}" />
                                            <input type="hidden" class="hdnLocationId" value="${item.LocationId}" />
                                            <input type="hidden" class="hdnCustomerId" value="${item.CustomerId}" />
                                            <input type="hidden" class="hdnItemClassId" value="${item.ItemClassId}" />
                                            <input type="hidden" class="clsGlCode" value="${item.GLCodeId}" />
                                            <input type="hidden" class="hdnlineOrder"  value="${item.lineOrder}" />
                                            <input type="hidden" class="hdnBillComLineItemId" value="${item.BillComLineItemId}" />
                                            <input type="hidden" class="hdnPurchaseOrderDetailId" value="${item.PurchaseOrderDetailId}" />
                                    </tr>
                                    `;

                        // Append the generated row to the table
                        $("#tblItems tbody").append(rowHtml);
                    });

                    $('.datetimepicker1').datetimepicker({
                        widgetPositioning: {
                           /* horizontal: 'auto', // Automatically adjusts horizontal alignment*/
                            vertical: 'bottom'  // Forces the picker to open below
                        },
                        useCurrent: false,
                        format: 'MM/DD/YYYY'
                    });
                    $('.datetimepicker2').datetimepicker({
                        widgetPositioning: {
                           /* horizontal: 'auto', // Automatically adjusts horizontal alignment*/
                            vertical: 'bottom'  // Forces the picker to open below
                        },
                        useCurrent: false,
                        format: 'MM/DD/YYYY'
                    });

                    $('#lblSubTotal').text('$ 0.00');
                    $('#lblTaxTotal').text('$ 0.00');
                    $('#lblTotal').text('$ 0.00');
                    $('#lblGrandTotal').text('$ 0.00');

                    $("#SalesTaxId").val('');
                    $("#hdnSalesTaxPercentage").text('0.000');
                    $(".SalesTaxPercentage").val(0);

                    $("#hdnSalesTaxAmount").text('0.00');
                    $(".SalesTaxAmount").val(0);
                    $('#TaxTotal').val(0);


                    // Populate the branch dropdown
                    $.each(res.Data.ListOfCustomer, function (index, customer) {
                        $('.customer').append($('<option>', {
                            value: customer.Value,
                            text: customer.Text
                        }));
                    });

                    // Populate the branch dropdown
                    $.each(res.Data.ListOfBranch, function (index, branch) {
                        $('.branchLoc').append($('<option>', {
                            value: branch.Value,
                            text: branch.Text
                        }));
                    });

                    // Populate the item class dropdown
                    $.each(res.Data.ListOfItemClass, function (index, itemClass) {
                        $('.itemclass').append($('<option>', {
                            value: itemClass.Value,
                            text: itemClass.Text
                        }));
                    });

                    $(".UOMforCustomerAndVendor").select2();

                    $(".form-control").droppable({
                        tolerance: 'pointer'
                    });

                    $(".select2").droppable({
                        tolerance: 'pointer'
                    });

                    if ($('#IsUseThisExpenseDescription').is(':checked')) {
                        $(".billNote").val($("#BillDescription").val());
                    }

                    document.querySelectorAll('input[type="text"],input[type="number"], textarea,select').forEach(function (input) {
                        input.addEventListener('focus', function () {
                            focusedInput = input;  // Set the currently focused input
                        });
                    });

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

                //service start and end date value set above
                //$("#tblItems tbody tr").each(function () {
                //    var ItemCodeId = $(this).closest('tr').find(".ItemDescription").val();

                //    if ($.inArray(ItemCodeId.toLowerCase(), res.Data.POReceiptItemServiceDateData[0].ItemCodeIds) != -1) {
                //        var ServiceStartDate = new Date(res.Data.POReceiptItemServiceDateData[0].ServiceStartDate)
                //        var ServiceDate = (ServiceStartDate.getMonth() + 1) + "/" + ServiceStartDate.getDate() + "/" + ServiceStartDate.getFullYear();
                //        $(this).closest('tr').find(".ServiceStartDate").val(ServiceDate);

                //        var ServiceEndDate = new Date(res.Data.POReceiptItemServiceDateData[0].ServiceEndDate)
                //        var ServiceEnd = (ServiceEndDate.getMonth() + 1) + "/" + ServiceEndDate.getDate() + "/" + ServiceEndDate.getFullYear();
                //        $(this).closest('tr').find(".ServiceEndDate").val(ServiceEnd);
                //    }
                //    else {
                //        $(this).closest('tr').find(".ServiceStartDate").val('');
                //        $(this).closest('tr').find(".ServiceEndDate").val('');
                //    }
                //});
            }
        });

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

        var todaydDate = new Date();
        var todayedueDateValue = (todaydDate.getMonth() + 1) + "/" + todaydDate.getDate() + "/" + todaydDate.getFullYear();
        var parts = todayedueDateValue.split('/');
        var montht = parts[0].padStart(2, '0');    // Ensure day has 2 digits
        var dayt = parts[1].padStart(2, '0');
        var yeart = parts[2];

        var formattedDueDatetoday = `${montht}/${dayt}/${yeart}`;

        $("#DueDate").val(formattedDueDate || formattedDueDatetoday);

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

                var parts = ServiceDate.split('/');
                var month = parts[0].padStart(2, '0');    // Ensure day has 2 digits
                var day = parts[1].padStart(2, '0');
                var year = parts[2];

                var formattedEndDate = `${month}/${day}/${year}`;

                $(that).closest('tr').find('.ServiceEndDate').val(formattedEndDate);
            }
        });

    });

    $(document).on("drop", ".txtquantity , .unitPrice", function (e) {
        TotalCaluculation(this);
    });

    $(document).on("blur", ".ServiceStartDate", function (e) {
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

                var parts = ServiceDate.split('/');
                var month = parts[0].padStart(2, '0');    // Ensure day has 2 digits
                var day = parts[1].padStart(2, '0');
                var year = parts[2];

                var formattedEndDate = `${month}/${day}/${year}`;

                $(that).closest('tr').find('.ServiceEndDate').val(formattedEndDate);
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
    $(document).on("submit", "#formPurchaseOrderInvoiceSave", function (e) {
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

                    var detailIndex = 0;
                    $('#tblItems tbody tr').each(function () {
                        var itemCodeId = $(this).find(".ItemCodeId").val();
                        var itemCodeName = $(this).find(".hdnItemCodeName").val();
                        var serviceStartDate = $(this).find(".ServiceStartDate").val();
                        var serviceEndDate = $(this).find(".ServiceEndDate").val();
                        var unitPrice = $(this).find('.UnitPrice').val();
                        var quantity = $(this).find('.hdnQuantity').val();
                        var total = $(this).find('.ttl').val();
                        var taxPercentage = $(this).find('.hdnTaxPercentage').val();
                        var tax = $(this).find('.hdnTax').val();
                        var note = $(this).find('.billNote').val();
                        var glCodeId = $(this).find('.GLCodeId').val();

                        var uomcustandvenorid = $(this).find('.hdnUOMforCustomerAndVendorId').val();
                        var customerId = $(this).find('.customer').val();
                        var locationId = $(this).find('.branchLoc').val();
                        var itemClassId = $(this).find('.itemclass').val();
                        var isBillable = $(this).find('.IsBillable').is(':checked');

                        var lineOrder = detailIndex;
                        var invoiceId = $("#InvoiceId").val();
                        if (invoiceId != undefined && invoiceId != '' && invoiceId != '00000000-0000-0000-0000-000000000000')
                            lineOrder = $(this).find('.hdnlineOrder').val();
                        var billComLineItemId = $(this).find('.hdnBillComLineItemId').val();
                        var purchaseOrderDetailId = $(this).find('.hdnPurchaseOrderDetailId').val();

                        // Append the data to the arr
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].ItemCodeId", value: itemCodeId });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].ItemCodeName", value: itemCodeName });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].ServiceStartDate", value: serviceStartDate });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].ServiceEndDate", value: serviceEndDate });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].UnitPrice", value: unitPrice });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].Quantity", value: quantity });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].GLCodeId", value: glCodeId });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].Total", value: total });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].TaxPercentage", value: taxPercentage });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].Tax", value: tax });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].Note", value: note });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].CustomerId", value: customerId });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].LocationId", value: locationId });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].ItemClassId", value: itemClassId });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].IsBillable", value: isBillable });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].UOMforCustomerAndVendorId", value: uomcustandvenorid });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].LineOrder", value: lineOrder });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].BillComLineItemId", value: billComLineItemId });
                        arr.push({ name: "PurchaseOrderInvoiceDetailViewModels[" + detailIndex + "].PurchaseOrderDetailId", value: purchaseOrderDetailId });

                        detailIndex++;
                    });


                    
                    for (var i = 0; i < fileQueue.length; i++) {
                        arr.push({ name: "Attachements[" + i + "].File", value: fileQueue[i], type: "file" });
                        arr.push({ name: "Attachements[" + i + "].FileName", value: fileQueue[i].name });
                    }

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
                    //window.location.href = "Edit?purchaseOrderId=" + res.Data + "&isListlocation=Yes#parentHorizontalTab2";
                    var isFromPayable = $("#hdnisFromPayable").val() !== '' ? $("#hdnisFromPayable").val().toString().toLowerCase() : 'false';
                    var tabIndex = $("#hdntabIndex").val() != '' ? $("#hdntabIndex").val() : 1;
                    //window.location.href = "Edit?purchaseOrderId=" + res.Data + "&isListlocation=Yes&isFromPayable=" + isFromPayable + "&tabIndex=" + tabIndex +"#parentHorizontalTab2";
                    window.location.href = "Edit?purchaseOrderId=" + res.Data + "&isListlocation=No&isFromPayable=" + isFromPayable + "&tabIndex=" + tabIndex + "#parentHorizontalTab2";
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

    $('#IsUseThisExpenseDescription').change(function () {
        if ($(this).is(':checked')) {
            $(".billNote").val($("#BillDescription").val());
            ////$(".billNote").prop("readonly", true);
        }
        else {
            ////$(".billNote").prop("readonly", false);
        }
    });

    $('#IsUseThisExpenseDescription').trigger('change');
    $("#btnAddNewItem").click(function () {
        var poId = $("#PurchaseOrderId").val();
        var count = $("#tblItems #tblItemsBody tr").length + 1;
        var _url = '/PurchaseOrder/AddNewItemInInvoiceDetail';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { purchaseId: poId, count: count },
            success: function (result) {
                $('#tblItems #tblItemsBody').append(result);

                ////$(".ItemDescription").select2();

                $(".UOMforCustomerAndVendor").select2();

                $(".form-control").droppable({
                    tolerance: 'pointer'
                });

                $(".select2").droppable({
                    tolerance: 'pointer'
                });

                $('.datetimepicker1').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY',
                    widgetPositioning: {
                        /*horizontal: 'auto',*/
                        vertical: 'bottom'
                    }
                });
                $('.datetimepicker2').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY',
                    widgetPositioning: {
                        /*horizontal: 'auto',*/
                        vertical: 'bottom'
                    }
                });

                if ($('#IsUseThisExpenseDescription').is(':checked')) {
                    $(".billNote").val($("#BillDescription").val());
                    ////$(".billNote").prop("readonly", true);
                }

                document.querySelectorAll('input[type="text"],input[type="number"], textarea,select').forEach(function (input) {
                    input.addEventListener('focus', function () {
                        focusedInput = input;  // Set the currently focused input
                    });
                });
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


});

function updateIframeSrc(url) {
    // Set the iframe's src to the clicked item's URL
    var items = document.querySelectorAll('.split__left h6');
    items.forEach(function (item) {
        item.classList.remove('selected-item');
    });

    // Add 'selected-item' class to the clicked item
    event.target.classList.add('selected-item');
    document.getElementById('pdfViewer').src = url + "#toolbar=0"; // Add toolbar=0 to disable the PDF viewer toolbar
}
//function allowDrag(event) {
//    event.preventDefault();
//}

//// Handle drop event
//function handleDrop(event) {
//    event.preventDefault();
//    const files = event.dataTransfer.files;
//    uploadFiles(files);
//}

//// Handle file selection
//function handleFileSelect(event) {
//    const files = event.target.files;
//    uploadFiles(files);
//}

//// Trigger file input click
function triggerFileInput() {
    document.getElementById("fileInput").click();
}

function uploadFiles() {
    /*const files = document.getElementById("fileInput").files;*/
    if (fileQueue.length > 0) {
        const formData = new FormData();

        $("#pdfViewerAddMode").removeClass('d-none');
        $("#divShowFileNames").removeClass('d-none');

        var file = fileQueue[0];

        if (file && file.type === "application/pdf") {
            var reader = new FileReader();

            // When the file is read successfully, display it in the iframe
            reader.onload = function (e) {
                var iframe = document.getElementById("pdfViewerAddMode");
                iframe.src = e.target.result + "#toolbar=0"; // Use the data URL from FileReader
            };

            reader.readAsDataURL(file);
        }

        $("#dropArea").addClass('d-none');

        // Display the names of the remaining files
        var html = "";
        var index = 0;

        //for (let i = 0; i < files.length; i++) {
        
        //}
        fileQueue.forEach(file => {
            html += `<div class="d-flex" style="padding:2px">
                          <h6 class="w-100 cursor-pointer attchfilename" onclick="updateIframeSrcFromQueue(${index++},this)" ">${file.name}</h6>
                     </div>`;
        });
        $("#divShowFileNames").append(html);

        $('#divShowFileNames h6:first').addClass('selected-item');

            //fileQueue.forEach(file => {
            //    formData.append('files', file);
            //});

        //for (let i = 0; i < files.length; i++) {
        //    formData.append("files", files[i]);
        //}

        //formData.append("invoiceId", $("#InvoiceId").val())
        //$.ajax({
        //    type: "POST",
        //    processData: false,
        //    contentType: false,
        //    data: formData,
        //    url: '/PurchaseOrder/SaveInvoiceWithFiles',
        //    success: function (res) {
        //        if (res.Code == 200) {
        //            location.reload();
        //        }
        //        else {
        //            toastr.error(res.Message, "Error");
        //        }
        //    },
        //    error: function (e) {
        //        toastr.success("Server get error response.", "Success");
        //    }
        //});

    } else {
        toastr.error("No files selected to save!", "Error");
    }
}

function updateIframeSrcFromQueue(index, event) {
    var items = document.querySelectorAll('.split__left h6');
    items.forEach(function (item) {
        item.classList.remove('selected-item');
    });

    $(event).closest('.attchfilename').addClass('selected-item');

    // Check if the file exists in the queue
    var file = fileQueue[index];
    if (file && file.type === "application/pdf") {
        var reader = new FileReader();

        reader.onload = function (e) {
            document.getElementById('pdfViewerAddMode').src = e.target.result + "#toolbar=0";
        };

        reader.readAsDataURL(file);
    } else {
        console.error("The selected file is not a PDF.");
    }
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
   /* $(that).closest('tr').find('.ttl').val(0.00);*/
    $(that).closest('tr').find('.taxPercentage').val(0.00);

    var itemCodeId = $(that).val();
    if (itemCodeId == undefined || itemCodeId == '') {
        return;
    }
    $(that).parent().parent().find("#addMessage").text('');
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
            if (!$('#IsUseThisExpenseDescription').is(':checked')) {
                $(that).closest('tr').find(".billNote").val(selectedText);
            }
            /*TotalCalculation(that);*/
        },
        error: function (e) {
        }
    });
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
    $("#formPurchaseOrderInvoiceSave").validate({
        rules: {
            PaymentCycleId: { required: true },
            InvoiceDate: { required: true },
            InvoiceNo: { required: true },
            /*ReceiptId: { required: true }*/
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

function InvoiceApproveEdit(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    //else {
    //    $("#modal-commons").modal('show');
    //    $("#id").val(Id);
    //    $('#statusid').val(2);

    //    return;
    //}
    else {
        $("#modal-commons").modal('show');
        $("#modal-commons #id").val(Id);
        $("#modal-commons #statusCode").val(2);
        $("#modal-commons #lblReason").text("Approve Reason ")
        $("#modal-commons .modal-title").text("Approve Reason");
        return;
    }
    var statuscode = 2;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                PageReaload();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function InvoiceRejectEdit(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-commons").modal('show');
        $("#modal-commons #id").val(Id);
        $("#modal-commons #statusCode").val(3)
        $("#modal-commons #lblReason").text("Reject Reason ")
        $("#modal-commons .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                PageReaload();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnDoneEdit", function (e) {
    var txtReason = $("#modal-commons #txtReason").val();
    var status = parseInt($("#modal-commons #statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#modal-commons #id").val();
    var statuscode = 3;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                PageReaload();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-commons").modal('hide');
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-commons").modal('hide');
});

$(document).on("click", "#btnAddNewBillNote", function (e) {
    $("#divAddBillNote").removeClass("d-none");
});

$(document).on("click", "#btnAddNotesToBill", function (e) {
    var txtnote = $("#txtAddNote").val();
    if (txtnote == "" || txtnote == undefined || txtnote == null) {
        toastr.info("Please enter note.", "Validation");
        return false;
    }
    var Id = $("#InvoiceId").val();

    var userType = 0;



    var _url = '/PurchaseOrder/SaveComment';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { InvoiceId: Id, Comment: txtnote, UserViewType: userType },
        success: function (res) {
            if (res.Code == 200) {
                var html = `<div class="row mb-4">
                                                  <div class="col-md-6">
                                                                        <p><b>`+ res.Data.CommentedBy +`</b></p>
                                                                        <p>`+ res.Data.Comments +`</p>
                                                                    </div>
                                                                    <div class="col-md-6">
                                                                        <span style="font-size:12px;">`+ res.Data.CommentDateStr +`</span>
                                                                    </div>
                                                                </div>`;

                var commentcount = (parseInt($(".hdnBillNotesCount").val()) ?? 0)+1;
                $(".lblnotescount").html("Notes on this bill (" + commentcount +")");
                toastr.success(res.Message, "Success");
                $("#txtAddNote").val("");
                $("#divAddBillNote").addClass("d-none");
                $(".divBillNotesList").prepend(html);
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });

});

function PageReaload() {
    location.reload();
    $("#InvoiceDetailTab").trigger('click');
}


function TotalCaluculation(that) {
    var quantity = parseFloat($(that).closest('tr').find('.hdnQuantity').val());
    var unitPrice = parseFloat($(that).closest('tr').find('.UnitPrice').val());
    var totalvalue = parseFloat($(that).closest('tr').find('.ttl').val());
    totalvalue = isNaN(totalvalue) ? 0 : totalvalue;
    var ttl = 0;
    //if (quantity > 0 && unitPrice > 0) {
    //    ttl = (quantity * unitPrice);
    //    $(that).closest('tr').find('.ttl').val((ttl).toFixed(2));
    $(that).closest('tr').find('.hdnTotal').val((totalvalue).toFixed(2));
    //}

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