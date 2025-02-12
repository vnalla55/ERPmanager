function POListPONumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListPONumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListPOTypeListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListPOTypeListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListActionListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListActionListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListBillableListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListBillableListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListBilledListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListBilledListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListVendorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListVendorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListRequestorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListRequestorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListLocationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListLocationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListSubmmitedByListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListSubmmitedByListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListApprovedByListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListApprovedByListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListInvoiceNumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListInvoiceNumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POListBatchNumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListBatchNumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function POOpenPONumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenPONumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenPOTypeListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenPOTypeListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenBillableListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenBillableListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenVendorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenVendorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenRequestorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenRequestorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenLocationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenLocationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenSubmmitedByListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenSubmmitedByListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenApprovedByListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenApprovedByListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenInvoiceNumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenInvoiceNumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POOpenBatchNumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POOpenBatchNumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function POClosePONumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POClosePONumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function POCloseVendorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POCloseVendorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}