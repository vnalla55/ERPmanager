$(document).ready(function () {

    $(document).on("submit", "#formEmailNoticeRecipients", function (e) {
        formEmailNoticeRecipientsValidation();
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
                    /* window.setTimeout(function () {*/
                    //window.location.href = "/Configuration/Index";
                    /*}, 2000);*/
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


function formEmailNoticeRecipientsValidation() {
    $.validator.addMethod("commaSeparatedEmails", function (value, element) {
        // Use a regular expression to check for valid email addresses in a comma-separated list
        var emailAddresses = value.split(",");
        var emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
        for (var i = 0; i < emailAddresses.length; i++) {
            if (!emailRegex.test(emailAddresses[i].trim())) {
                return false;
            }
        }
        return true;
    }, "Please enter a valid email addresses.");
    $("#formEmailNoticeRecipients").validate({
        rules: {
            AFEreview: { required: true, commaSeparatedEmails: true },
            ExcessiveHours: { required: true, commaSeparatedEmails: true },
            FieldTicketReview: { required: true, commaSeparatedEmails: true },
            POArchived: { required: true, commaSeparatedEmails: true },
            PORequestReview: { required: true, commaSeparatedEmails: true },
            POUnbilled: { required: true, commaSeparatedEmails: true },

            ManageVendors: { required: true, commaSeparatedEmails: true },
            ExpenseManagement: { required: true, commaSeparatedEmails: true },
            LeaseLocation: { required: true, commaSeparatedEmails: true },
            POTransferRequests: { required: true, commaSeparatedEmails: true },
            ItemCodes: { required: true, commaSeparatedEmails: true },
            BatchBills: { required: true, commaSeparatedEmails: true },
            POBills: { required: true, commaSeparatedEmails: true },
            TimeOffRequest: { required: true, commaSeparatedEmails: true },
            ClockInClockOut: { required: true, commaSeparatedEmails: true },
            PerDiemSetting: { required: true, commaSeparatedEmails: true },
            PerDiemRequest: { required: true, commaSeparatedEmails: true },
            MileageSetting: { required: true, commaSeparatedEmails: true },
            MileageRequest: { required: true, commaSeparatedEmails: true },
            UserManagement: { required: true, commaSeparatedEmails: true },
            UnitofMeasure: { required: true, commaSeparatedEmails: true },
            ProjectsQuotes: { required: true, commaSeparatedEmails: true },
            ChangeOrders: { required: true, commaSeparatedEmails: true },
            ProjectsQuotesCustomer: { required: true, commaSeparatedEmails: true },
            ChangeOrdersCustomer: { required: true, commaSeparatedEmails: true },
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

     //$("body").on("click", "#btnEmailNoticeRecipients", function (e) {
        //    e.preventDefault();
        //    $.ajax({
        //        url: "/Configuration/EmailNoticeRecipientsList",
        //        type: "GET",
        //        success: function (response) {
        //            $('#EmailNoticeRecipientsList').html(response);
        //        },
        //        error: function () {
        //            alert("hi")
        //        }
        //    });
        //});