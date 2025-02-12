
$(document).ready(function () {
    $('#maintable tr').find('th:last, td:last').remove();

    var f = document.forms['formPurchaseOrder'];
    for (var i = 0, fLen = f.length; i < fLen; i++) {
        f.elements[i].disabled = true;
    }
    $('button').prop('disabled', false);

    var f1 = document.forms['frmInvoice'];
    for (var i = 0, fLen = f1.length; i < fLen; i++) {
        f1.elements[i].disabled = true;
    }
    $('button').prop('disabled', false);

    var f2 = document.forms['formAddComments'];
    for (var i = 0, fLen = f2.length; i < fLen; i++) {
        f2.elements[i].disabled = true;
    }
    $('button').prop('disabled', false);
});


function PrivewFiles() {
    $(".divInvoiceDetails").addClass("d-none");
    $(".divDocumentViewer").removeClass("d-none");

    var documentType = 'type="application/pdf"';
    var isSafari = /^((?!chrome|android).)*safari/i.test(navigator.userAgent);

    if (isSafari) {
        documentType = '';
    }

    var html = '<div class="col-md-12">' +
        '<div class="col-12" >' +
        '<div class="row gutter-20">' +
        '<embed id="embedJobsheet" src="" ' + documentType + ' frameBorder="0" scrolling="auto" style="height:750px;width:100%;"/>' +
        '</div></div></div>'
    if ($('#POInvoice_DocumentFile')[0].files[0] == undefined || $('#POInvoice_DocumentFile')[0].files[0] == '') {
        if ($(".fullPath").val() != undefined && $(".fullPath").val() != '') {
            $("#documentViewer").html('');
            $("#documentViewer").html(html);
            $("#documentViewer embed").attr('src', '');
            $("#documentViewer embed").attr('src', $(".fullPath").val());
            return;
        }
        $(".divInvoiceDetails").removeClass("d-none");
        $(".divDocumentViewer").addClass("d-none");
        toastr.error("Please Select File.", "Error");
        return;
    }
    var formData = new FormData();
    formData.append("files", $('#POInvoice_DocumentFile')[0].files[0]);
    var _url = '/PurchaseOrder/InvoiceView';
    $.ajax(
        {
            url: _url,
            data: formData,
            processData: false,
            contentType: false,
            type: "POST",
            success: function (data) {
                $("#documentViewer").html('');
                $("#documentViewer").html(html);
                $("#documentViewer embed").attr('src', '');
                $("#documentViewer embed").attr('src', '/images/PriviewInvoice.pdf');
            }
        }
    );
}

function ClosePrivewFiles() {
    $(".divInvoiceDetails").removeClass("d-none");
    $(".divDocumentViewer").addClass("d-none");
}

function PageReaload() {
    location.reload();
    $("#InvoiceDetailTab").trigger('click');
}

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