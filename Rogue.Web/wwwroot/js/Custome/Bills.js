$('#parentHorizontalTab').easyResponsiveTabs({
    type: 'default', //Types: default, vertical, accordion
    width: 'auto', //auto or any width like 600px
    fit: true, // 100% fit in a container
    tabidentify: 'hor_1', // The tab groups identifier
    activate: function (event) { // Callback function if tab is switched
        var $tab = $(this);
        var $info = $('#nested-tabInfo');
        var $name = $('span', $info);
        $name.text($tab.text());
        $info.show();
    }
});

function AddPaymentInfoFromInvoice(invoiceId, purchaseId) {
    var _url = '/PurchaseOrder/AddPaymentInfo?PurchaseOrderId=' + purchaseId + '&InvoicePaymentId=' + invoiceId;
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            $("#AddPaymentInfo").modal('show');
            $("#AddPaymentInfo .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function deleteBill(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/Bills/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    /*$('#ProcessListGrid').data('kendoGrid').dataSource.read();*/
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

function GetProcessBillList(pageNo) {
    $('#divLoading').show();
    isLoading = true;
    var _url = '/Bills/GetProcessBillList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { pageNumber: pageNo },
        /*async: false,*/
        success: function (result) {

            if (result && result.trim() != "") {
                /*$(".list-group").html('');*/
                $(".list-group").append(result);
                if ($(".list-group .list-group-item").length <= 5) {
                    var firstItem = document.querySelector('.bill-item');
                    if (firstItem) {
                        firstItem.click();
                    }
                }
            } else {
                hasMoreData = false;
            }
            isLoading = false;
            $('#divLoading').hide();
            // Add event listener for the list items
            //document.querySelectorAll('.bill-item1').forEach(function (item) {
            //    item.addEventListener('click', function (e) {
            //        e.preventDefault();

            //        // Remove active class from all items
            //        document.querySelectorAll('.bill-item').forEach(function (i) {
            //            i.classList.remove('active');
            //            $(i).parent(".list-group-item").removeClass('active');
            //        });

            //        // Set clicked item as active
            //        item.classList.add('active');
            //        $(item).parent(".list-group-item").addClass('active');

            //        // Load the selected PDF
            //        var pdfUrl = item.getAttribute('data-pdf');
            //        loadPDF(pdfUrl);
            //    });
            //});

            // Optionally, load the first PDF by default
            //var firstItem = document.querySelector('.bill-item');
            //if (firstItem) {
            //    firstItem.click();
            //}
        },
        error: function (jqXHR) {
            isLoading = false;
            $('#divLoading').hide();
        },
        complete: function (jqXHR, status) {
            isLoading = false;
            $('#divLoading').hide();
        }
    });
}

function LoadBillFile(that) {
    document.querySelectorAll('.bill-item').forEach(function (i) {
        i.classList.remove('active');
        $(i).parent(".list-group-item").removeClass('active');
    });

    //Set clicked item as active
    that.classList.add('active');
    $(that).parent(".list-group-item").addClass('active');

    //Load the selected PDF
    var pdfUrl = that.getAttribute('data-pdf');
    loadPDF(pdfUrl);
}

function loadPDF(pdfFile) {
    var pdfUrl = "/Bills/GetFile?fileName=" + pdfFile;

    // Get the iframe element
    var iframe = document.getElementById('pdfViewer');

    // Set the iframe's src attribute with additional parameters (e.g., hiding toolbar)
    iframe.src = pdfUrl + "#toolbar=0";
}

function loadPDF1(pdfFile) {
    // URL to get the PDF file from the server
    var pdfUrl = "/Bills/GetFile?fileName=" + pdfFile;

    // Load PDF.js and render PDF into the canvas
    var canvas = document.getElementById('pdfCanvas');
    var ctx = canvas.getContext('2d');

    // Set PDF.js worker source (optional but recommended for compatibility)
    pdfjsLib.GlobalWorkerOptions.workerSrc = 'https://cdnjs.cloudflare.com/ajax/libs/pdf.js/2.12.313/pdf.worker.min.js';

    // Fetch the PDF document from the URL
    pdfjsLib.getDocument(pdfUrl).promise.then(function (pdf) {
        // As an example, render the first page of the PDF
        pdf.getPage(1).then(function (page) {
            // Set the scale for zooming (1.5 is a good starting point)
            var scale = 1.5;
            var viewport = page.getViewport({ scale: scale });

            // Resize the canvas to fit the PDF page dimensions
            canvas.height = viewport.height;
            canvas.width = viewport.width;

            // Define render context to render the PDF page into the canvas
            var renderContext = {
                canvasContext: ctx,
                viewport: viewport
            };

            // Render the page
            page.render(renderContext);
        });
    }).catch(function (error) {
        console.error('Error loading PDF:', error);
    });
}



function ReadParamProcessList() {
    var SearchText = document.getElementById('SerchTextProcessBill').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamBillsClosedList() {
    var SearchText = document.getElementById('SerchTextBillsClosed').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamInvoicesOnHoldList() {
    var SearchText = document.getElementById('SerchTextInvoiceOnHold').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamInvoicesReadyToBatchList() {
    var SearchText = document.getElementById('SerchTextInvoiceReadyToBatch').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamWaitingforApprovalList() {
    var SearchText = document.getElementById('SerchTextWaitingforApproval').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamInvoicesPartiallyPaidList() {
    var SearchText = document.getElementById('SerchTextPatiallyPaid').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportSendToBillList() {
    var SearchText = document.getElementById('SerchTextSendToBillList').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}



$(document).ready(function () {

    $("#btnDelete").prop("disabled", true);
    if ($("#IsAddNewBill").val() == 'YES') {
        $('#AddNewBill').trigger('click');
    }

    GetProcessBillList(1);

    const bar = document.querySelector('.split__bar');
    const left = document.querySelector('.split__left');
    let mouse_is_down = false;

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


    const dragArea = document.getElementById('dragArea');
    const fileInput = document.getElementById('fileInput');
    const selectFileBtn = document.getElementById('selectFileBtn');
    const progressBar = document.getElementById('progressBar');
    const uploadProgress = document.getElementById('uploadProgress');
    const statusText = document.getElementById('statusText');

    let fileQueue = [];
    let filesToRemove = []; 
    let currentIndex = 0;

    // Handle click for the file select button
    selectFileBtn.addEventListener('click', () => fileInput.click());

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
            SendAllFilesForDupicateCheck();
            //uploadNextFile(); //temprory undo
        }
    }

    function SendAllFilesForDupicateCheck() {
        if (fileQueue != undefined || fileQueue != null || fileQueue.length > 0) {

            var formData = new FormData();
            fileQueue.forEach(file => {
                formData.append('Invoices', file);
            });

            $.ajax({
                type: "POST",
                processData: false,
                contentType: false,
                data: formData,
                url: '/Bills/CheckDuplicateBills',
                success: function (res) {
                    if (res.Code == 1 || res.Code == 2) {
                        if (res.Data != null) {
                            filesToRemove = res.Data.map(file => file.OriginalFileName);
                            var html = "";
                            filesToRemove.forEach(fileName => {
                                html += "<p>";
                                html += fileName;
                                html += "</p>";
                            });
                        }
                        $('#duplicateModal').modal('show');
                        $('#duplicateModal .modal-body #divDuplicatefilename').html(html);
                    }
                    else {
                        uploadNextFile();
                    }
                },
                error: function (e) {
                    toastr.success("Server get error response.", "Success");
                }
            });
        }
    }

    $('#continueAnywayBtn').on('click', function () {
        $('#duplicateModal').modal('hide'); 
        uploadNextFile();

        //fileQueue=fileQueue.filter(p=>p.name!="Invoice_9641_from_Nimble_Crane 3.pdf")
    });

    $('#noAnywayBtn').on('click', function () {
        $('#duplicateModal').modal('hide');
        /*fileQueue = fileQueue.filter(p => p.name != "Invoice_9641_from_Nimble_Crane 3.pdf")*/
        fileQueue = fileQueue.filter(p => !filesToRemove.includes(p.name));
        removeFilesByNames(filesToRemove);
        uploadNextFile();
    });

    // Function to upload the next file in the queue
    function uploadNextFile() {
        if (currentIndex < fileQueue.length) {
            uploadFile(fileQueue);
        } else {
            console.log('All files uploaded.');
        }
    }

    function removeFilesByNames(fileNames) {
        const dt = new DataTransfer();
        const input = document.getElementById('fileInput');
        const { files } = input;

        for (let i = 0; i < files.length; i++) {
            const file = files[i];
            // Add files to DataTransfer object except the ones whose names are in the fileNames array
            if (!fileNames.includes(file.name)) {
                dt.items.add(file);
            }
        }

        // Assign the updated file list back to the input element
        input.files = dt.files;
    }

    // Function to upload a single file
    function uploadFile(files) {
        var formData = new FormData();
        formData.append('invoice', files[0]);
        $.ajax({
            type: "POST",
            processData: false,
            contentType: false,
            data: formData,
            url: '/Bills/Bill',
            success: function (res) {
                if (res.Code == 200) {
                    var totalFile = files.length;
                    var remainingFiles = Array.from(files).slice(1); // Exclude the first file
                    if (totalFile > 1) {
                        toastr.success("First bill uploaded successfully. Processing the remaining bills in background.", "Success");
                        /*$.when($('#ProcessListGrid').data('kendoGrid').dataSource.read()).done(function () {*/
                        SendRemainingFiles(remainingFiles);
                        /*});*/
                    }
                    else {
                        toastr.success("Bill uploaded successfully.", "Success");
                        /*$('#ProcessListGrid').data('kendoGrid').dataSource.read();*/
                    }
                    if (res.Data != undefined && res.Data != null && res.Data.length > 0)
                        CreateBill(res.Data[0].ImageName, res.Data[0].VendorName, res.Data[0].ImageName)
                }
                else {
                    toastr.error(res.Message, "Error");
                }
                //$('#ProcessListGrid').data('kendoGrid').dataSource.read().done(function () {
                //    sendRemainingFiles(remainingFiles);
                //})
            },
            error: function (e) {
                toastr.success("Server get error response.", "Success");
            }
        });
        //progressBar.style.display = 'block';
        //statusText.textContent = `Uploading file ${index + 1} of ${fileQueue.length}: ${file.name}`;

        //const formData = new FormData();
        //formData.append('file', file);

        //const xhr = new XMLHttpRequest();
        //xhr.open('POST', '/File/UploadPdf', true);

        //// Update progress bar
        //xhr.upload.onprogress = (event) => {
        //    if (event.lengthComputable) {
        //        const percentComplete = (event.loaded / event.total) * 100;
        //        uploadProgress.value = percentComplete;
        //    }
        //};

        //xhr.onload = () => {
        //    if (xhr.status === 200) {
        //        alert(`File ${file.name} uploaded successfully.`);
        //        currentIndex++;
        //        uploadNextFile(); // Move to the next file after successful upload
        //    } else {
        //        alert(`Failed to upload file ${file.name}.`);
        //    }

        //    // Reset progress bar after each file
        //    uploadProgress.value = 0;
        //    if (currentIndex >= fileQueue.length) {
        //        progressBar.style.display = 'none';
        //        statusText.textContent = '';
        //    }
        //};

        //xhr.send(formData);
    }

    $(document).on("click", "#btnDone", function (e) {
        var txtReason = $("#modal-commons #txtReason").val();
        var status = parseInt($("#modal-commons #statusCode").val());
        if (status == 3) {
            if (txtReason == "" || txtReason == undefined || txtReason == null) {
                toastr.info("Please enter reject reason.", "Validation");
                return false;
            }
        }
        var Id = $("#id").val();
        var _url = '/PurchaseOrder/InvoiceApproveReject';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id, status: status, reason: txtReason },
            success: function (res) {
                if (res.Code == 200) {
                    $('#InvoicesReadyToBatchListGrid').data('kendoGrid').dataSource.read();
                    $('#InvoicesOnHoldListGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                    $("#modal-commons #txtReason").val("");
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
    //$(".dropdown-toggle").on("click", function () {
    //    $(".inner").sortable();
    //});

    POGridLoadHideColumn('InvoiceOnHoldList', 'InvoicesOnHoldListGrid');

    POGridLoadHideColumnSelect('POBatchList', 'SendToBillListGrid');
    POGridLoadHideColumnSelect('InvoiceReadyToBatchList', 'InvoicesReadyToBatchListGrid');
    POGridLoadHideColumnSelect('WaitingforApprovalList', 'WaitingforApprovalListGrid');

    gridLoadHideColumnProcessList();
    gridLoadHideColumnBillsClosed();

    var pageNumber = 1;
    var isLoading = false;  // Prevent multiple triggers
    var hasMoreData = true;
    let throttleTimer;
    $('#billListPanel').on('scroll', function () {
        if (throttleTimer) {
            clearTimeout(throttleTimer);
        }
        var $panel = $(this);
        var scrollTop = $panel.scrollTop();  // Distance from the top of the scrollable div
        var scrollHeight = $panel[0].scrollHeight;  // Total height of the scrollable div
        var clientHeight = $panel.innerHeight();  // Visible height of the div
        throttleTimer = setTimeout(function () {
            if (scrollTop + clientHeight >= scrollHeight - 10 && !isLoading && hasMoreData) {
                pageNumber++;  // Increment page number
                GetProcessBillList(pageNumber);  // Call function to load more bills
            }
        }, 200);  // Throttle time, adjust as needed
    });

    $(document).on("change", "#columnameInvoicesReadyToBatch", function (e) {
        var grid = $("#InvoicesReadyToBatchListGrid").data("kendoGrid");
        var ColumnName = $("#columnameInvoicesReadyToBatch").val();
        if (findValueInArray("Bill #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("Bill Total ($)", ColumnName)) {
            grid.showColumn("InvoiceAmount");
        }
        else {
            grid.hideColumn("InvoiceAmount");
        }
        if (findValueInArray("Bill Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Bill Status", ColumnName)) {
            grid.showColumn("InvoiceApprovedStatus");
        }
        else {
            grid.hideColumn("InvoiceApprovedStatus");
        }
    });

    $(document).on("change", "#columnameWaitingforApproval", function (e) {
        var grid = $("#WaitingforApprovalListGrid").data("kendoGrid");
        var ColumnName = $("#columnameWaitingforApproval").val();
        if (findValueInArray("Bill #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("Bill Total ($)", ColumnName)) {
            grid.showColumn("InvoiceAmount");
        }
        else {
            grid.hideColumn("InvoiceAmount");
        }
        if (findValueInArray("Bill Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Bill Status", ColumnName)) {
            grid.showColumn("InvoiceApprovedStatus");
        }
        else {
            grid.hideColumn("InvoiceApprovedStatus");
        }
    });

    $(document).on("change", "#columnameInvoicesOnHold", function (e) {
        var grid = $("#InvoicesOnHoldListGrid").data("kendoGrid");
        var ColumnName = $("#columnameInvoicesOnHold").val();
        if (findValueInArray("Bill #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("Bill Total ($)", ColumnName)) {
            grid.showColumn("InvoiceAmount");
        }
        else {
            grid.hideColumn("InvoiceAmount");
        }
        if (findValueInArray("Bill Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Bill Status", ColumnName)) {
            grid.showColumn("InvoiceStatus");
        }
        else {
            grid.hideColumn("InvoiceStatus");
        }
    });

    $(document).on("change", "#columnamePOBatchList", function (e) {
        var grid = $("#SendToBillListGrid").data("kendoGrid");
        var ColumnName = $("#columnamePOBatchList").val();
        if (findValueInArray("Batch #", ColumnName)) {
            grid.showColumn("BatchNo");
        }
        else {
            grid.hideColumn("BatchNo");
        }
        if (findValueInArray("Submitted Date", ColumnName)) {
            grid.showColumn("SubmittedDate");
        }
        else {
            grid.hideColumn("SubmittedDate");
        }
        if (findValueInArray("Submitted By", ColumnName)) {
            grid.showColumn("SubmittedBy");
        }
        else {
            grid.hideColumn("SubmittedBy");
        }
        if (findValueInArray("Bill Quantity", ColumnName)) {
            grid.showColumn("InvoiceQty");
        }
        else {
            grid.hideColumn("InvoiceQty");
        }
        if (findValueInArray("Total Batch Cost ($)", ColumnName)) {
            grid.showColumn("TotalBatchCost");
        }
        else {
            grid.hideColumn("TotalBatchCost");
        }
        if (findValueInArray("Bill out Total ($)", ColumnName)) {
            grid.showColumn("BillOutTotal");
        }
        else {
            grid.hideColumn("BillOutTotal");
        }
        if (findValueInArray("Net Profit Margin %", ColumnName)) {
            grid.showColumn("Markup");
        }
        else {
            grid.hideColumn("Markup");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("BatchStatusText");
        }
        else {
            grid.hideColumn("BatchStatusText");
        }


    });

    $(document).on("change", "#columnameProcessBills", function (e) {
        var grid = $("#ProcessListGrid").data("kendoGrid");
        var ColumnName = $("#columnameProcessBills").val();
        if (findValueInArray("Bill No", ColumnName)) {
            grid.showColumn("BillNo");
        }
        else {
            grid.hideColumn("BillNo");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Invoice No", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Invoice Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Po No", ColumnName)) {
            grid.showColumn("PoNo");
        }
        else {
            grid.hideColumn("PoNo");
        }
        if (findValueInArray("Total ($)", ColumnName)) {
            grid.showColumn("Total");
        }
        else {
            grid.hideColumn("Total");
        }
    });

    $(document).on("change", "#columnameBillsClosed", function (e) {
        var grid = $("#BillsClosedListGrid").data("kendoGrid");
        var ColumnName = $("#columnameBillsClosed").val();
        if (findValueInArray("Bill #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PONo");
        }
        else {
            grid.hideColumn("PONo");
        }
        if (findValueInArray("Bill Amount ($)", ColumnName)) {
            grid.showColumn("InvoiceAmount");
        }
        else {
            grid.hideColumn("InvoiceAmount");
        }
        if (findValueInArray("Bill Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Vendor Name", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Bill Status", ColumnName)) {
            grid.showColumn("InvoiceApprovedStatus");
        }
        else {
            grid.hideColumn("InvoiceApprovedStatus");
        }
    });

    function SendRemainingFiles(files) {
        var formData = new FormData();
        files.forEach(file => {
            formData.append('Invoices', file);
        });

        $.ajax({
            type: "POST",
            processData: false,
            contentType: false,
            //async: false,
            data: formData,
            url: '/Bills/Bills',
            success: function (res) {
                if (res.Code == 200) {
                    /*$('#ProcessListGrid').data('kendoGrid').dataSource.read();*/
                    toastr.success("Bill uploaded successfully.", "Success");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            error: function (e) {
                toastr.success("Server get error response.", "Success");
            }
        });
    }

    $(document).on("submit", "#formPurchaseOrderInvoicePopulate", function (e) {
        BillValidation();
        e.preventDefault();
        var files = $('#Invoices').prop("files");
        var formData = new FormData();
        formData.append('invoice', files[0]);

        $.ajax({
            type: "POST",
            processData: false,
            contentType: false,
            data: formData,
            url: '/Bills/Bill',
            success: function (res) {
                if (res.Code == 200) {
                    var totalFile = files.length;
                    var remainingFiles = Array.from(files).slice(1); // Exclude the first file
                    $("#FileModel #Invoices").val(null);
                    $("#FileModel").modal("hide");
                    if (totalFile > 1) {
                        toastr.success("First bill uploaded successfully. Processing the remaining bills in background.", "Success");
                        /*$.when($('#ProcessListGrid').data('kendoGrid').dataSource.read()).done(function () {*/
                        SendRemainingFiles(remainingFiles);
                        /*});*/
                    }
                    else {
                        toastr.success("Bill uploaded successfully.", "Success");
                        /*$('#ProcessListGrid').data('kendoGrid').dataSource.read();*/
                    }
                    if (res.Data != undefined && res.Data != null && res.Data.length > 0)
                        CreateBill(res.Data[0].ImageName, res.Data[0].VendorName, res.Data[0].ImageName)
                }
                else {
                    toastr.error(res.Message, "Error");
                }
                //$('#ProcessListGrid').data('kendoGrid').dataSource.read().done(function () {
                //    sendRemainingFiles(remainingFiles);
                //})
            },
            error: function (e) {
                toastr.success("Server get error response.", "Success");
            }
        });



        // Add the file(s) to the FormData object
        //formData.append('invoice', files[0]);
        //$.ajax({
        //    type: "POST",
        //    processData: false,
        //    contentType: false,
        //    data: formData,
        //    url: '/Bills/Bill',
        //    success: function (res) {
        //        //remaining file send hrer
        //        toastr.info(res.Message, "Info");
        //    },
        //    error: function (e) {
        //        // Handle error
        //    }
        //});


        //var form = $(this);
        //form.ajaxSubmit({
        //    beforeSubmit: function (arr, $form, options) {
        //        if (!form.valid()) {
        //            return false;
        //        }
        //        else {
        //            return true;
        //        }
        //    },
        //    success: function (res) {
        //        if (res.Code == 200) {
        //            $('#ProcessListGrid').data('kendoGrid').dataSource.read();
        //            $("#FileModel #Invoices").val(null);
        //            $("#FileModel").modal("hide");
        //            toastr.success(res.Message, "Success");
        //        }
        //        else if (res.Code == 208) {
        //            toastr.info(res.Message, "Info");
        //        }
        //        else {
        //            toastr.error(res.Message, "Error");
        //        }
        //    },
        //    Errors: function () {
        //        toastr.success("Server get error response.", "Success");
        //    }
        //});
        //return false;
    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("click", "#btnReviewBill", function (e) {
        var mainelemnt = $("#billListPanel a.active");
        if (mainelemnt != undefined) {
            var imageName = $(mainelemnt).find('#hdnImageName').val();
            var vendorName = $(mainelemnt).find('#hdnVendorName').val();
            var billNo = $(mainelemnt).find('#hdnBillNo').val();
            showLoader();

            CreateBill(imageName, vendorName, billNo);
        }
    });

    $('#SelectAll').on('change', function () {
        // Set all .chk-bill checkboxes to the same checked state as 'Select All'
        $('.chk-bill').prop('checked', $(this).is(':checked'));
    });

    // When any individual checkbox is clicked
    /*$('.chk-bill').on('change', function () {*/
    $(document).on("change", ".chk-bill", function (e) {
        // Check if all checkboxes are checked
        var allChecked = $('.chk-bill:checked').length === $('.chk-bill').length;
        if ($('.chk-bill:checked').length >= 1) {
            $("#btnReviewBill").prop("disabled", true);
            $("#btnDelete").prop("disabled", false);
        }
        else {
            $("#btnReviewBill").prop("disabled", false);
            $("#btnDelete").prop("disabled", true);
        }

        if ($('.chk-bill:checked').length == 1) {
            $("#btnReviewBill").prop("disabled", false);
        }
        // Set 'Select All' checkbox to checked if all are checked, otherwise uncheck
        $('#SelectAll').prop('checked', allChecked);
    });

    $('#btnDelete').on('click', function () {
        var selectedProcessBillIds = [];
        var isChecked = false;

        // Loop through checkboxes and collect values for checked items
        $('.chk-bill:checked').each(function () {
            isChecked = true; // At least one checkbox is checked
            var processBillId = $(this).data('id');
            selectedProcessBillIds.push(processBillId); // Collect the ProcessBillId
        });

        // If no checkbox is selected, show an alert and return
        if (!isChecked) {
            toastr.info("Please select at least one bill to delete.", "Info");
            /*alert("Please select at least one bill to delete.");*/
            return;
        }
        else {
            if (confirm("Are you sure you want to delete selected Bills?")) {
                var _url = '/Bills/DeleteBills';
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: selectedProcessBillIds },
                    success: function (res) {
                        if (res.Code == 200) {
                            toastr.success(res.Message, "Success");
                            $('.chk-bill:checked').each(function () {
                                $(this).parent('.list-group-item').remove();
                            });
                            $(".list-group .list-group-item a:first").click();
                            $("#btnReviewBill").prop("disabled", false);
                            $("#btnDelete").prop("disabled", true);
                        }
                        else {
                            toastr.success(res.Message, "Error");
                        }
                    },
                    error: function (err) {
                        toastr.error(err, "Error");
                    }
                });
            }
        }
    });

    var firstItem = document.querySelector('.bill-item');
    if (firstItem) {
        firstItem.click();
    }

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#WaitingforApprovalListGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
});

//Super Admin All Checked JT Approve / Reject 
function AllINVApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#WaitingforApprovalListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/Bills/ChangeApprovedStatus',
                    data: { bIdS: idSArr, status: status },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            CommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            CommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            CommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#modal-common #idsList").val(idSArr);
                $("#modal-common #statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Bill.", "Validation");
    }
}


// SuperAdmin only Grid approve /reject
function ApproveOrReject(JobTicketId, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/Bills/ChangeApprovedStatus',
                data: { bIdS: JobTicketId, status: status },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        CommonGridRefresh();
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        CommonGridRefresh();
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#modal-common #id").val(JobTicketId);
            $("#modal-common #statusCode").val(3)
            $("#modal-common #lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

// SuperAdmin Reason In Reject
$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#modal-common #txtReason").val();
    var status = parseInt($("#modal-common #statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var IdS = [];

    if ($("#modal-common #id").val() != "" && $("#modal-common #id").val() != null) {
        IdS.push($("#modal-common #id").val());
    } else if ($("#modal-common #idsList").val() != "" && $("#modal-common #idsList").val() != null) {
        IdS = $("#modal-common #idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/Bills/ChangeApprovedStatus',
        data: { bIdS: IdS, status: status, reason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
                ClearCommonModal();
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");
                ClearCommonModal();
            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
                ClearCommonModal();
            }
            else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllJTList').prop('checked', false);

        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#modal-common #txtReason").val("");
    $("#modal-common #id").val('');
    $("#modal-common #idsList").val('');
}

function CommonGridRefresh() {
    $('#WaitingforApprovalListGrid').data('kendoGrid').dataSource.read();
    $('#InvoicesOnHoldListGrid').data('kendoGrid').dataSource.read();  
    $('#InvoicesReadyToBatchListGrid').data('kendoGrid').dataSource.read();
}

$(document).on("submit", "#formPOInvoicePaymentInfo", function (e) {
    POInvoicePaymentInfoValidation();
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
                $("#AddPaymentInfo").modal('hide');
                //window.location.href = "/PurchaseOrder/SaveOrUpdatePaymentInfo";
                if ($('#InvoicesReadyToBatchListGrid').data('kendoGrid') != undefined) {
                    $('#InvoicesReadyToBatchListGrid').data('kendoGrid').dataSource.read();
                    $('#BillsClosedListGrid').data('kendoGrid').dataSource.read();
                }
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

function POInvoicePaymentInfoValidation() {
    $("#formPOInvoicePaymentInfo").validate({
        rules: {
            PaymentMethodId: { required: true },
            PaymentDate: { required: true },
            DueDate: { required: true },
            ConfirmationNo: { required: true },
            Amount: { required: true },
            ReferenceNumber: { required: true },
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


function GetBatchDetail(Id, Amount) {
    if (parseFloat(Amount) > 0) {
        var _url = '/Bills/GetBillPaymentList?id=' + Id;
        $.ajax({
            url: _url,
            type: 'POST',
            data: { id: Id },
            success: function (result) {
                $("#ItemDetails").modal('show');
                $("#ItemDetails .modal-title").html("Payment Information");
                $("#ItemDetails .modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

$(document).on("click", "#tabProcessBills", function (e) {
    SetTimeOut("ProcessListGrid");
});

$(document).on("click", "#tabInvoicesonHold", function (e) {
    SetTimeOut("InvoicesOnHoldListGrid");
});

$(document).on("click", "#tabInvoicesreadytoBatch", function (e) {
    SetTimeOut("InvoicesReadyToBatchListGrid");
});
$(document).on("click", "#tabWaitingforApproval", function (e) {
    SetTimeOut("WaitingforApprovalListGrid");
});

$(document).on("click", "#tabPartiallyPaidBills", function (e) {
    SetTimeOut("InvoicesPartiallyPaidListGrid");
});

$(document).on("click", "#tabApprover", function (e) {
    SetTimeOut("SendToBillListGrid");
});

$(document).on("click", "#tabBillsClosed", function (e) {
    SetTimeOut("BillsClosedListGrid");
});

function SetTimeOut(gridName) {
    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 100)
}

function CreateBill(fileName, vendorName, billNo) {
    window.location.href = "/Bills/CreateBill?fileName=" + fileName + "&vendorName=" + vendorName + "&billNo=" + billNo
}

$("#columnamePOReadyToBatchList").selectpicker({
    liveSearch: true
});

$("#columnameInvoicesOnHold").selectpicker({
    liveSearch: true
});

$("#columnameInvoicesReadyToBatch").selectpicker({
    liveSearch: true
});

$("#columnameWaitingforApproval").selectpicker({
    liveSearch: true
});

$("#columnamePOBatchList").selectpicker({
    liveSearch: true
});
function BillValidation() {
    $("#formPurchaseOrderInvoicePopulate").validate({
        rules: {
            Invoices: { required: true }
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

function findValueInArray(value, arr) {
    for (var i = 0; i < arr.length; i++) {
        var name = arr[i];
        if (name == value) {
            return true;
        }
    }
    return false;
}

function POGridLoadHideColumn(gridName, kendoGridName) {
    var _url = '/PurchaseOrder/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        data: { gridName: gridName },
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $('#' + kendoGridName).data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });
                var newOrder = response.Data;
                newOrder.unshift({ ColumnName: 'Select' });
                var grid = $('#' + kendoGridName).data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === "Select" || this.title === "Select") {
                                grid.reorderColumn(0, this); // Move "select" to index 0
                            } else {
                                if (this.field === field.ColumnName) {
                                    grid.reorderColumn(i, this);
                                }
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}
//function POGridLoadHideColumnSelect(gridName, kendoGridName) {
//    var _url = '/PurchaseOrder/GetGridColumnDynamic';
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        data: { gridName: gridName },
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != null) {
//                response.Data.forEach(function (item) {
//                    var grid = $('#' + kendoGridName).data("kendoGrid");
//                    if (grid != undefined) {
//                        var ColumnName = item.ColumnName;
//                        if (item.IsVisible) {
//                            grid.showColumn(ColumnName);
//                        } else {
//                            grid.hideColumn(ColumnName);
//                        }
//                    }
//                });

//            }
//        },
//        error: function () {
//        }
//    });
//}
function POGridLoadHideColumnSelect(gridName, kendoGridName) {
    var _url = '/PurchaseOrder/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        data: { gridName: gridName },
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                var grid = $('#' + kendoGridName).data("kendoGrid");
                if (grid != undefined) {
                    // Exclude the selection column from reordering
                    var selectionColumn = grid.columns[0]; // Assuming the selection column is the first one
                    var selectionColumnIndex = grid.columns.indexOf(selectionColumn);
                    response.Data.forEach(function (item, index) {
                        var columnName = item.ColumnName;
                        if (columnName !== 'select') {
                            // Show or hide columns
                            if (item.IsVisible) {
                                grid.showColumn(columnName);
                            } else {
                                grid.hideColumn(columnName);
                            }
                            var newIndex = index < selectionColumnIndex ? index : index + 1;
                            grid.reorderColumn(newIndex, grid.columns.find(c => c.field === columnName));
                        }
                    });
                }
            }
        },
        error: function () {
            // Handle errors here
        }
    });
}

function POBatchListGridSaveColumn() {
    var grid = $("#SendToBillListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName == 'BatchId' || data.ColumnName == 'BatchStatus') {
    //        }
    //        else {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        //if (data.ColumnName != 'BatchId') {
    //        if (data.ColumnName == 'BatchId' || data.ColumnName == 'BatchStatus') {
    //        }
    //        else {
    //            arr.push(data);
    //        }
    //    }
    //}
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });
    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SavePOBatchListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function InvoiceReadyToBatchGridSaveColumn() {
    var grid = $("#InvoicesReadyToBatchListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId') {
    //        }
    //        else
    //            arr.push(data);

    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        //if (data.ColumnName != 'PurchaseOrderId' || data.ColumnName != 'InvoiceId' || data.ColumnName != 'InvoiceApprovedStatus') {
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId') {
    //        }
    //        else
    //            arr.push(data);
    //        //}
    //    }
    //}
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });
    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SaveInvoiceReadyToBatchListColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function WaitingforApprovalGridSaveColumn() {
    var grid = $("#WaitingforApprovalListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });
    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SaveWaitingforApprovalListColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}


function InvoiceOnHoldListGridSaveColumn() {
    var grid = $("#InvoicesOnHoldListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId') {
    //        }
    //        else
    //            arr.push(data);

    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        //if (data.ColumnName != 'PurchaseOrderId' || data.ColumnName != 'InvoiceId' || data.ColumnName != 'InvoiceApprovedStatus') {
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId') {
    //        }
    //        else
    //            arr.push(data);
    //        //}
    //    }
    //}
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });
    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SaveInvoiceOnHoldListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

$(document).on("click", "#btnInvoice", function (e) {

    //var grid = $("#BatchPOListGrid").data("kendoGrid");
    var grid = $("#InvoicesReadyToBatchListGrid").data("kendoGrid");

    /*let findDuplicates = arr => arr.filter((item, index) => arr.indexOf(item) != index)*/
    //let check = (list) => list.every(item => list.indexOf(item) === 0);
    //var DupVendor = [];
    //grid.tbody.find("input:checked").closest("tr").each(function (index) {
    //    var row = $(this);
    //    var grid = row.closest(".k-grid").data("kendoGrid");
    //    var dataItem = grid.dataItem(row);
    //    DupVendor.push(dataItem.InvoiceId);
    //});
    /*var Duplicate = findDuplicates(DupVendor)*/
    /*if (Duplicate.length > 0) {*/
    //var IsAllSameVendor = check(DupVendor);
    //if (IsAllSameVendor == false) {
    //    toastr.info("Please select same vendor invoice.", "Validation");
    //    return;
    //}
    var allApprovedbills = true;
    var idArr = [];

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        if (dataItem.InvoiceApprovedStatus == 2) {
            idArr.push(dataItem.InvoiceId);
        }
        else {
            allApprovedbills = false;
        }
    });

    if (allApprovedbills == false) {
        toastr.info("Please Select Approved Bills", "Validation");
        return false;
    }

    var _url = '/PurchaseOrder/BatchInvoice';
    if (idArr.length > 0) {
        if (confirm("Are you sure you want to Batch Invoice?")) {
            $.ajax({
                url: _url,
                type: 'POST',
                dataType: 'json',
                data: { IdList: idArr },
                success: function (res) {
                    if (res.Code == 200) {
                        toastr.success(res.Message, "Success");
                        $('#SendToBillListGrid').data('kendoGrid').dataSource.read();
                        $('#InvoicesReadyToBatchListGrid').data('kendoGrid').dataSource.read();
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    toastr.error("Error while inserting data", "error");
                }
            });
        }
    }
    else {
        toastr.info("Please select at least one Batch.", "Validation");
    }

});

$(document).on("click", "#btnSendToBill", function (e) {
    var idArr = [];
    var allApproved = true;
    var grid = $("#SendToBillListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        if (dataItem.BatchStatus == 2) {
            idArr.push(dataItem.BatchId);
        }
        else {
            allApproved = false;
        }

    });
    if (allApproved == false) {
        toastr.info("Please Select Approved Batches", "Validation");
        return false;
    }

    var _url = '/PurchaseOrder/SendToBill';
    if (idArr.length > 0) {
        if (confirm("Are you sure you want to SendToBill.Com?")) {
            $.ajax({
                url: _url,
                type: 'POST',
                dataType: 'json',
                data: { IdList: idArr },
                success: function (res) {
                    if (res.Code == 200) {
                        toastr.success(res.Message, "Success");
                        $('#SendToBillListGrid').data('kendoGrid').dataSource.read();
                        $('#CloseListGrid').data('kendoGrid').dataSource.read();
                        $('#POListGrid').data('kendoGrid').dataSource.read();
                        $('#BillsClosedListGrid').data('kendoGrid').dataSource.read();
                    } else {
                        toastr.error(res.Message, "Error");
                    }
                },
                error: function () {
                    toastr.error("Error while inserting data", "error");
                }
            });
        }
    }
    else {
        toastr.info("Please select at least one Batch.", "Validation");
    }

});

function BatchInvoiceApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-BatchInvoice").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#lblReason").text("Approve Reason ")
        $("#modal-BatchInvoice .modal-title").text("Approve Reason");
        $("#txtReason").val("");
        return;
    }
    var statuscode = 2;
    var _url = '/PurchaseOrder/BatchInvoiceChangeApprovedStatus';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { batchId: Id, approvedStatus: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#SendToBillListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function BatchInvoiceReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-BatchInvoice").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-BatchInvoice .modal-title").text("Reject Reason");
        $("#txtReason").val("");
        return;
    }
    var statuscode = 3;
    var _url = '/PurchaseOrder/BatchInvoiceChangeApprovedStatus';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { batchId: Id, approvedStatus: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#SendToBillListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function SearchInvoicesOnHoldList() {
    if (document.getElementById('SerchTextInvoiceOnHold').value != null && document.getElementById('SerchTextInvoiceOnHold').value.trim() != '') {
        $("#InvoicesOnHoldListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchBillsClosedList() {
    if (document.getElementById('SerchTextBillsClosed').value != null && document.getElementById('SerchTextBillsClosed').value.trim() != '') {
        $("#BillsClosedListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchInvoicesReadyToBatchList() {
    if (document.getElementById('SerchTextInvoiceReadyToBatch').value != null && document.getElementById('SerchTextInvoiceReadyToBatch').value.trim() != '') {
        $("#InvoicesReadyToBatchListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchWaitingforApprovalList() {
    if (document.getElementById('SerchTextWaitingforApproval').value != null && document.getElementById('SerchTextWaitingforApproval').value.trim() != '') {
        $("#WaitingforApprovalListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchInvoicesPartillyPaidList() {
    if (document.getElementById('SerchTextPatiallyPaid').value != null && document.getElementById('SerchTextPatiallyPaid').value.trim() != '') {
        $("#InvoicesPartiallyPaidListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchSendToBillList() {
    if (document.getElementById('SerchTextSendToBillList').value != null && document.getElementById('SerchTextSendToBillList').value.trim() != '') {
        $("#SendToBillListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchProcessBillList() {
    if (document.getElementById('SerchTextProcessBill').value != null && document.getElementById('SerchTextProcessBill').value.trim() != '') {
        $("#ProcessListGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SerchTextProcessBill").keypress(function (event) {
    if (event.which == 13) {
        SearchProcessBillList();
    }
});

$("#SerchTextBillsClosed").keypress(function (event) {
    if (event.which == 13) {
        SearchBillsClosedList();
    }
});

$("#SerchTextSendToBillList").keypress(function (event) {
    if (event.which == 13) {
        SearchSendToBillList();
    }
});

$("#SerchTextInvoiceOnHold").keypress(function (event) {
    if (event.which == 13) {
        SearchInvoicesOnHoldList();
    }
});

$("#SerchTextInvoiceReadyToBatch").keypress(function (event) {
    if (event.which == 13) {
        SearchInvoicesReadyToBatchList();
    }
});
$("#SerchTextWaitingforApproval").keypress(function (event) {
    if (event.which == 13) {
        SearchWaitingforApprovalList();
    }
});

$("#SerchTextPatiallyPaid").keypress(function (event) {
    if (event.which == 13) {
        SearchInvoicesPartillyPaidList();
    }
});

function ClearSearchProcessBillList() {
    $("#SerchTextProcessBill").val('');
    ClearAllFilters("ProcessListGrid");
}

function ClearSearchBillsClosed() {
    $("#SerchTextBillsClosed").val('');
    ClearAllFilters("BillsClosedListGrid");
}
function ClearSearchInvoicesOnHoldList() {
    $("#SerchTextInvoiceOnHold").val('');
    ClearAllFilters("InvoicesOnHoldListGrid");
}

function ClearSearchInvoicesReadyToBatchList() {
    $("#SerchTextInvoiceReadyToBatch").val('');
    ClearAllFilters("InvoicesReadyToBatchListGrid");
}
function ClearSearchWaitingforApprovalList() {
    $("#SerchTextWaitingforApproval").val('');
    ClearAllFilters("WaitingforApprovalListGrid");
}

function ClearSearchInvoicesPartillyPaidList() {
    $("#SerchTextPatiallyPaid").val('');
    ClearAllFilters("InvoicesPartiallyPaidListGrid");
}

function ClearSearchSendToBillList() {
    $("#SerchTextSendToBillList").val('');
    ClearAllFilters("SendToBillListGrid");
}

$(document).on("click", "#btnBatchInvoiceOk", function (e) {
    var txtReason = $("#modal-BatchInvoice #txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#id").val();
    var statuscode = 3;
    if (txtReason.length > 250) {
        toastr.info("Maximum 250 characters are allowed!", "Validation");
        return false;
    }
    var _url = '/PurchaseOrder/BatchInvoiceChangeApprovedStatus';
    $.ajax({
        type: "POST",
        url: _url,
        data: { batchId: Id, approvedStatus: status, rejectReason: txtReason },
        dataType: "json",
        success: function (res) {
            if (res.Code == 200) {
                $('#SendToBillListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-BatchInvoice").modal('hide');
            } else {
                toastr.error(res.Msg, "Error");
            }
        },
        error: function () {
            toastr.error("Error while inserting data", "Error");
        }
    });
    $("#modal-BatchInvoice").modal('hide');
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

//////FROM Unpaid Bill
////function InvoiceApproveEdit(Id) {
////    if (!confirm('Are you sure, you want to Approve ?')) {
////        return;
////    }
////    else {
////        $("#modal-commons").modal('show');
////        $("#modal-commons #txtReason").val('');
////        $("#modal-commons #id").val(Id);
////        $("#modal-commons #statusCode").val(2);
////        $("#modal-commons #lblReason").text("Approve Reason ")
////        $("#modal-commons .modal-title").text("Approve Reason");
////        return;
////    }
////    var statuscode = 2;
////    var _url = '/PurchaseOrder/InvoiceApproveReject';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { id: Id, status: statuscode },
////        success: function (res) {
////            if (res.Code == 200) {
////                toastr.success(res.Message, "Success");
////                $('#InvoicesReadyToBatchListGrid').data('kendoGrid').dataSource.read();
////                $('#InvoicesOnHoldListGrid').data('kendoGrid').dataSource.read();
////            } else {
////                toastr.error(res.Message, "Error");
////            }
////        }, or: function (err) {
////            toastr.error(err, "Error");
////        }
////    });
////}

//////FROM Unpaid Bill
////function InvoiceRejectEdit(Id) {
////    if (!confirm('Are you sure, you want to Reject ?')) {
////        return;
////    }
////    else {
////        $("#modal-commons").modal('show');
////        $("#modal-commons #txtReason").val('');
////        $("#modal-commons #id").val(Id);
////        $("#modal-commons #statusCode").val(3)
////        $("#modal-commons #lblReason").text("Reject Reason ")
////        $("#modal-commons .modal-title").text("Reject Reason");
////        return;
////    }
////    var statuscode = 3;
////    var _url = '/PurchaseOrder/InvoiceApproveReject';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        dataType: 'json',
////        data: { id: Id, status: statuscode },
////        success: function (res) {
////            if (res.Code == 200) {
////                toastr.success(res.Message, "Success");
////                PageReaload();
////            } else {
////                toastr.error(res.Message, "Error");
////            }
////        }, or: function (err) {
////            toastr.error(err, "Error");
////        }
////    });
////}

function BillsNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/BillsNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function BillVendorNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/BillVendorNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function BillInvoiceNumberFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/BillInvoiceNumberFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function BillsPoNumberFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/BillsPoNumberFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function HoldBillsNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/HoldBillsNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function HoldBillVendorNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/HoldBillVendorNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function HoldBillPONumberFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/HoldBillPONumberFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function UnPaidBillsNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/UnPaidBillsNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function UnPaidHoldBillVendorNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/UnPaidHoldBillVendorNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function UnPaidHoldBillPONumberFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/UnPaidHoldBillPONumberFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function BatchBillsBatchNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/BatchBillsBatchNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function BatchBillSubmittedByNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/BatchBillSubmittedByNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ClosedBillsNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/ClosedBillsNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function CloseddBillVendorNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/CloseddBillVendorNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ClosedBillPONumberFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Bills/ClosedBillPONumberFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function gridLoadHideColumnProcessList() {
    var _url = '/PurchaseOrder/GetGridProcessList';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ProcessListGrid").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                var grid = $("#ProcessListGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}

function ProcessBillsSaveColumn() {

    var grid = $("#ProcessListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SaveGridColumnProcessList';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
$("#columnameProcessBills").selectpicker({
    liveSearch: true
});

function gridLoadHideColumnBillsClosed() {
    var _url = '/PurchaseOrder/GetGridBillsClosed';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#BillsClosedListGrid").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                var grid = $("#BillsClosedListGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}


function BillsClosedSaveColumn() {

    var grid = $("#BillsClosedListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SaveGridColumnBillsClosed';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
$("#columnameBillsClosed").selectpicker({
    liveSearch: true
});


