var fileCollection = new Array;
var latitude = 0;
var longitude = 0;
var addre;

// JobTicket Performance Cache Manager - Phase 1 Implementation
class JobTicketCacheManager {
    constructor() {
        this.memoryCache = new Map();
        this.maxMemoryMB = 50;
        this.maxMemoryBytes = this.maxMemoryMB * 1024 * 1024;
        this.defaultTTL = 1800000; // 30 minutes
        this.stats = {
            hits: 0,
            misses: 0,
            memoryUsage: 0,
            evictions: 0
        };

        // Auto-cleanup every 10 minutes
        setInterval(() => this._cleanup(), 600000);

        console.log(`JobTicket Cache Manager initialized - Max Memory: ${this.maxMemoryMB}MB`);
    }

    get(key) {
        const item = this.memoryCache.get(key);
        if (!item) {
            this.stats.misses++;
            return null;
        }

        // Check TTL expiration
        if (Date.now() > item.timestamp + item.ttl) {
            this.memoryCache.delete(key);
            this.stats.misses++;
            return null;
        }

        this.stats.hits++;
        item.lastAccessed = Date.now(); // Update for LRU
        return item.data;
    }

    set(key, data, ttl = this.defaultTTL) {
        try {
            const dataSize = JSON.stringify(data).length * 2; // Rough byte estimation

            // Check memory limit and evict if needed
            while (this.stats.memoryUsage + dataSize > this.maxMemoryBytes && this.memoryCache.size > 0) {
                this._evictLRU();
            }

            // Don't cache if single item is too large
            if (dataSize > 1024 * 1024) { // 1MB limit per item
                console.warn(`Cache item too large: ${key} (${Math.round(dataSize/1024)}KB)`);
                return false;
            }

            const item = {
                data: data,
                timestamp: Date.now(),
                ttl: ttl,
                lastAccessed: Date.now(),
                size: dataSize
            };

            // Remove existing item if updating
            if (this.memoryCache.has(key)) {
                const oldItem = this.memoryCache.get(key);
                this.stats.memoryUsage -= oldItem.size;
            }

            this.memoryCache.set(key, item);
            this.stats.memoryUsage += dataSize;

            return true;
        } catch (error) {
            console.error(`Cache set error for key ${key}:`, error);
            return false;
        }
    }

    invalidate(pattern) {
        let removed = 0;
        for (const [key, item] of this.memoryCache.entries()) {
            if (key.includes(pattern)) {
                this.stats.memoryUsage -= item.size;
                this.memoryCache.delete(key);
                removed++;
            }
        }
        console.log(`Cache invalidated ${removed} items matching pattern: ${pattern}`);
        return removed;
    }

    _evictLRU() {
        let oldestKey = null;
        let oldestTime = Date.now();

        for (const [key, item] of this.memoryCache.entries()) {
            if (item.lastAccessed < oldestTime) {
                oldestTime = item.lastAccessed;
                oldestKey = key;
            }
        }

        if (oldestKey) {
            const item = this.memoryCache.get(oldestKey);
            this.stats.memoryUsage -= item.size;
            this.memoryCache.delete(oldestKey);
            this.stats.evictions++;
        }
    }

    _cleanup() {
        const now = Date.now();
        let cleaned = 0;

        for (const [key, item] of this.memoryCache.entries()) {
            if (now > item.timestamp + item.ttl) {
                this.stats.memoryUsage -= item.size;
                this.memoryCache.delete(key);
                cleaned++;
            }
        }

        if (cleaned > 0) {
            console.log(`Cache cleanup removed ${cleaned} expired items`);
        }
    }

    getStats() {
        const hitRate = this.stats.hits + this.stats.misses > 0
            ? (this.stats.hits / (this.stats.hits + this.stats.misses) * 100).toFixed(1)
            : '0.0';

        return {
            hitRate: `${hitRate}%`,
            totalRequests: this.stats.hits + this.stats.misses,
            memoryUsageMB: (this.stats.memoryUsage / (1024 * 1024)).toFixed(2),
            cachedItems: this.memoryCache.size,
            evictions: this.stats.evictions
        };
    }

    clear() {
        this.memoryCache.clear();
        this.stats = { hits: 0, misses: 0, memoryUsage: 0, evictions: 0 };
        console.log('Cache cleared');
    }

    // Cache invalidation patterns for business logic changes
    invalidateByPattern(pattern) {
        const keysToDelete = [];
        for (const key of this.memoryCache.keys()) {
            if (key.includes(pattern)) {
                keysToDelete.push(key);
            }
        }

        keysToDelete.forEach(key => {
            const item = this.memoryCache.get(key);
            if (item) {
                this.stats.memoryUsage -= item.size;
            }
            this.memoryCache.delete(key);
        });

        if (keysToDelete.length > 0) {
            console.log(`Cache invalidated ${keysToDelete.length} entries matching pattern: ${pattern}`);
        }
        return keysToDelete.length;
    }

    // Invalidate all customer-related caches when customer data changes
    invalidateCustomerCaches(customerId) {
        const patterns = [
            `subcustomer_${customerId}`,
            `afe_${customerId}`,
            `branch_mapping_`
        ];

        let totalInvalidated = 0;
        patterns.forEach(pattern => {
            totalInvalidated += this.invalidateByPattern(pattern);
        });

        console.log(`Invalidated ${totalInvalidated} customer-related cache entries for customer: ${customerId}`);
        return totalInvalidated;
    }

    // Global cache refresh - use sparingly
    invalidateAll() {
        const entryCount = this.memoryCache.size;
        this.memoryCache.clear();
        this.stats.memoryUsage = 0;
        console.log(`Cache completely cleared. Removed ${entryCount} entries.`);
        return entryCount;
    }

    // Cache-specific logging with detailed statistics
    logCacheStats() {
        console.log('=== JobTicket Cache Statistics ===');
        console.log(`Total Hits: ${this.stats.hits}`);
        console.log(`Total Misses: ${this.stats.misses}`);
        console.log(`Hit Rate: ${this.stats.hits + this.stats.misses > 0 ? ((this.stats.hits / (this.stats.hits + this.stats.misses)) * 100).toFixed(2) : 0}%`);
        console.log(`Memory Usage: ${(this.stats.memoryUsage / 1024 / 1024).toFixed(2)} MB / ${this.maxMemoryMB} MB`);
        console.log(`Total Evictions: ${this.stats.evictions}`);
        console.log(`Total Entries: ${this.memoryCache.size}`);
        console.log('================================');
    }

    // Performance monitoring - get cache performance metrics
    getPerformanceMetrics() {
        return {
            hitRate: this.stats.hits + this.stats.misses > 0 ?
                ((this.stats.hits / (this.stats.hits + this.stats.misses)) * 100) : 0,
            memoryUsagePercent: (this.stats.memoryUsage / this.maxMemoryBytes) * 100,
            totalEntries: this.memoryCache.size,
            memoryUsageMB: this.stats.memoryUsage / 1024 / 1024,
            stats: { ...this.stats }
        };
    }
}

// Initialize global cache manager
const jobTicketCache = new JobTicketCacheManager();

// Global performance monitoring functions (accessible from browser console)
window.jobTicketCacheStats = function() {
    jobTicketCache.logCacheStats();
    return jobTicketCache.getPerformanceMetrics();
};

window.jobTicketCacheInvalidate = function(pattern) {
    if (!pattern) {
        console.log('Usage: jobTicketCacheInvalidate("pattern") or jobTicketCacheInvalidate("all")');
        console.log('Examples:');
        console.log('  jobTicketCacheInvalidate("branch_mapping_") - invalidate all branch mappings');
        console.log('  jobTicketCacheInvalidate("afe_12345") - invalidate AFE data for customer 12345');
        console.log('  jobTicketCacheInvalidate("all") - clear entire cache');
        return;
    }

    if (pattern === 'all') {
        return jobTicketCache.invalidateAll();
    } else {
        return jobTicketCache.invalidateByPattern(pattern);
    }
};

window.jobTicketCacheCustomerInvalidate = function(customerId) {
    if (!customerId) {
        console.log('Usage: jobTicketCacheCustomerInvalidate(customerId)');
        console.log('Example: jobTicketCacheCustomerInvalidate(12345)');
        return;
    }
    return jobTicketCache.invalidateCustomerCaches(customerId);
};

// Performance tracking - log cache stats every 5 minutes in debug builds
if (console && console.log) {
    setInterval(() => {
        const metrics = jobTicketCache.getPerformanceMetrics();
        if (metrics.stats.hits + metrics.stats.misses > 0) {
            console.log(`JobTicket Cache Performance - Hit Rate: ${metrics.hitRate.toFixed(1)}%, Memory: ${metrics.memoryUsageMB.toFixed(1)}MB`);
        }
    }, 300000); // 5 minutes
}

async function reverseGeocode(lat, lng) {
    const url = `https://maps.googleapis.com/maps/api/geocode/json?latlng=${lat},${lng}&key=${googleMapsApiKey}`;
    try {
        if (lat == 0 && lng == 0) {
            return { country: "", state: "", city: "", streetAddress: "" };
        }
        const addressData = localStorage.getItem('addressData');
        if (addressData != null) {
            const { formattedDate, streetAddress, cityStateZip, country } = JSON.parse(addressData);
            return { formattedDate, streetAddress, cityStateZip, country };
        }
        const response = await fetch(url);
        const data = await response.json();

        if (data.status !== "OK" || !data.results || data.results.length === 0) {
            throw new Error("No results found");
        }

        const result = data.results[0];

        //const result = {
        //    address_components: [
        //        {
        //            long_name: "1600",
        //            short_name: "1600",
        //            types: ["street_number"]
        //        },
        //        {
        //            long_name: "Amphitheatre Parkway",
        //            short_name: "Amphitheatre Pkwy",
        //            types: ["route"]
        //        },
        //        {
        //            long_name: "Mountain View",
        //            short_name: "Mountain View",
        //            types: ["locality", "political"]
        //        },
        //        {
        //            long_name: "Santa Clara County",
        //            short_name: "Santa Clara County",
        //            types: ["administrative_area_level_2", "political"]
        //        },
        //        {
        //            long_name: "California",
        //            short_name: "CA",
        //            types: ["administrative_area_level_1", "political"]
        //        },
        //        {
        //            long_name: "United States",
        //            short_name: "US",
        //            types: ["country", "political"]
        //        },
        //        {
        //            long_name: "94043",
        //            short_name: "94043",
        //            types: ["postal_code"]
        //        }
        //    ],
        //    formatted_address: "1600 Amphitheatre Parkway, Mountain View, CA 94043, USA",
        //    geometry: {
        //        location: {
        //            lat: 37.4224764,
        //            lng: -122.0842499
        //        },
        //        location_type: "ROOFTOP",
        //        viewport: {
        //            northeast: {
        //                lat: 37.4238253802915,
        //                lng: -122.0829009197085
        //            },
        //            southwest: {
        //                lat: 37.4211274197085,
        //                lng: -122.0855988802915
        //            }
        //        }
        //    },
        //    place_id: "ChIJ2eUgeAK6j4ARbn5u_wAGqWA",
        //    types: ["street_address"]
        //};

        const components = result.address_components;

        let country = "", state = "", city = "", postalCode = "", streetNumber = "", route = "";

        components.forEach(component => {
            const { types, long_name } = component;

            if (types.includes("country")) {
                country = long_name;
            } else if (types.includes("administrative_area_level_1")) {
                state = long_name;
            } else if (types.includes("locality")) {
                city = long_name;
            } else if (types.includes("postal_code")) {
                postalCode = long_name;
            } else if (types.includes("street_number")) {
                streetNumber = long_name;
            } else if (types.includes("route")) {
                route = long_name;
            }
        });

        const streetAddress = `${streetNumber} ${route}`.trim();
        const cityStateZip = `${city} ${state} ${postalCode}`.trim();

        const now = new Date();
        const formattedDate = now.toLocaleString("en-US", {
            month: "short",
            day: "numeric",
            year: "numeric",
            hour: "numeric",
            minute: "2-digit",
            second: "2-digit",
            hour12: true
        }).replace(",", "")
            .replace(" AM", "AM").replace(" PM", "PM").replace(",", " at ");
        const finalOutput = `${formattedDate}\n${streetAddress}\n${cityStateZip}\n${country}`;
        console.log(finalOutput);
        const addre = { formattedDate, streetAddress, cityStateZip, country };
        localStorage.setItem('addressData', JSON.stringify(addre));
        return { formattedDate, streetAddress, cityStateZip, country };
    } catch (error) {
        console.error("Geocoding failed:", error);
        return { formattedDate: "", streetAddress: "", cityStateZip: "", country: "" };
    }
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

function ReadParamTransportApprovedTicket() {
    var SearchText = document.getElementById('SearchText2').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}
function SearchApprovedJobTicket() {
    if (document.getElementById('SearchText2').value != null && document.getElementById('SearchText2').value.trim() != '') {
        $("#ApprovedJobTicketGrid").data("kendoGrid").dataSource.page(1);
    }
}
$("#SearchText2").keypress(function (event) {
    if (event.which == 13) {
        SearchApprovedJobTicket();
    }
});
function ClearSearchApprovedTicket() {
    $("#SearchText2").val('');
    ClearAllFilters("ApprovedJobTicketGrid");
}




function fetchJobTicketPrintFilePdf(jobTicketId) {
    console.log("Triggered fetchJobTicketPrintFilePdf for:", jobTicketId); // Debug log
    // So you can verify it hits
    $.ajax({
        url: '/JobTicket/GenerateJobTicketPdf',
        type: 'POST',
        data: { id: jobTicketId },
        success: function (response) {
            console.log("PDF generation response:", response); // Debug log
            if (response && response.PrintFileName) {
                $('#JobTicketGrid').data('kendoGrid').dataSource.read();
                $('#ApprovedJobTicketGrid').data('kendoGrid').dataSource.read();
                window.open(response.PrintFileName, '_blank');
            } else {
                toastr.error("Failed to generate PDF JobTicket.", "Error");
            }
        },
        error: function (xhr) {
            console.error("AJAX Error:", xhr);
            toastr.error("An error occurred while generating the JobTicket PDF.", "Error");
        }
    });
}

function showHideRowJT(row) {
    if ($("#" + row).is(':visible')) {
        $("#" + row).toggle();
    } else {
        var _url = '/JobTicket/ViewHistoryDetail';
        $.ajax({
            url: _url,
            type: 'GET',
            data: { id: row },
            success: function (result) {
                $("#tbl-" + row + " tbody").html(result);
                $("#" + row).toggle();
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

//const convertTime12to24 = (time12h, toRemove = 0) => {
//    const [time, modifier] = time12h.split(' ');

//    let [hours, minutes] = time.split(':');

//    if (hours === '12') {
//        hours = '00';
//    }
//    if (toRemove != 0) {
//        var decimalHours = toRemove;
//        var n = new Date(0, 0);
//        n.setMinutes(+Math.round(decimalHours * 60));
//        var hr = n.getHours()
//        var mnt = n.getMinutes()

//        hours = parseInt(hours) - parseInt(hr);
//        if (minutes != '00' && parseInt(minutes) != 0 && parseInt(minutes) > parseInt(mnt))
//            minutes = parseInt(minutes) - parseInt(mnt);
//        else if (mnt == 0) {
//            hours = hours;
//        }
//        else {
//            hours = hours - 1;
//            minutes = 60 - parseInt(mnt);
//        }
//    }

//    if (modifier === 'PM') {
//        hours = parseInt(hours, 10) + 12;
//    }

//    return `${hours}:${minutes}`;
//}

function formatTime(timeString) {
    const [hourString, minute] = timeString.split(":");
    const hour = +hourString % 24;
    return (hour % 12 || 12) + ":" + minute + (hour < 12 ? " AM" : " PM");
}


$(document).ready(function () {
    $('.ServicesPOListIds').select2();
    $('#ItemClassIds').select2({
        placeholder: "--Select--",
        allowClear: true,
        width: '100%'
    });
    $(".po-dropdown").select2();
    var selectedArr = [];
    $('.ServicesPOListIds').each(function () {
        var selectedval = $(this).val();
        if (selectedval) {
            selectedArr.push(selectedval);
        }
    });
    $('.ServicesPOListIds').each(function () {
        const $select = $(this);
        $select.find('option').each(function () {
            const optionVal = $(this).attr('value');
            if (optionVal && selectedArr.includes(optionVal) && !$select.val()?.includes(optionVal)) {
                $(this).remove();
            }
        });
    });

    $("#CustomerId").select2();
    $("#CustomerForemanId").select2();
    if (typeof initializeServiceSelect2 === "function") {
        initializeServiceSelect2('#tblServices');
        initializeServiceSelect2('.container-fluid');
    }
    $("#LeaseLocationId").select2();

    $("#SupervisorId").select2();
    GetAfeNumber();
    //initializeServiceSelect2();
    //initializeServiceSelect2('#tblServices, #mobileviewjtservice');
    PrepareSummary();

    var locationOfTab = $("#locationTab").val();
    if (locationOfTab != undefined && locationOfTab == 'p3') {
        $('#tabInvoices').click()
    }

    var ids = $(".resp-tab-active").attr('id')
    var tabtext = $("#" + ids).text()
    if (tabtext != undefined && tabtext != '' && tabtext != null) {
        var hdnStatus = $("#hdnApprovedTicketsId").val() ? parseInt($("#hdnApprovedTicketsId").val()) : -1;
        if (hdnStatus == 1) {
            $("#mainHeaderName").text('Review Tickets');
        }
        else if (hdnStatus == 2) {
            $("#mainHeaderName").text('Approved Field Tickets');
        }
        else if (hdnStatus == 3) {
            $("#mainHeaderName").text('Rejected Field Tickets');
        }
        else if (hdnStatus == -1) {
            $("#mainHeaderName").text(tabtext); //Field Ticket List
        }
        else {
            $("#mainHeaderName").text(tabtext)
        }
    }


    //$(document).on("change", ".startTime", function (e) {
    //    var start = $(this).closest('tr').find('.startTime').val();
    //    var end = $(this).closest('tr').find('.endTime').val();
    //    s = start.split(':');
    //    e = end.split(':');
    //    min = e[1] - s[1];
    //    hour_carry = 0;
    //    if (min < 0) {
    //        min += 60;
    //        hour_carry += 1;
    //    }
    //    hour = e[0] - s[0] - hour_carry;
    //    min = ((min / 60) * 100).toString();

    //    if ((start <= end) || end == '00:00') {
    //        if (hour != undefined && hour != NaN && hour > 0)
    //            $(this).closest('tr').find('.empHours').val(hour);
    //    }
    //    else if ($('.endTime').val() != '') {
    //        toastr.info("Please select valid start time!.", "Validation");
    //        /*$(this).closest('tr').find('.startTime').focus();*/
    //    }


    //});

    $('.startTime').datetimepicker({
        useCurrent: true,
        format: "hh:mm A",
        //defaultDate: new Date()
    }).on('dp.change', function (e) {
        StartTimePic(this);
    });
    //}).on('dp.show', function () {
    //});

    $('.endTime').datetimepicker({
        useCurrent: true,
        format: "hh:mm A"
    }).on('dp.change', function (e) {
        EndTimePic(this);
    });


    //var hasstartFired = false;
    //$(document).on("blur", ".startTime", function (e) {
    //    //if (!hasstartFired) {
    //    //    hasstartFired = true;

    //    //}
    //});

    //$(document).on("change", ".endTime", function (e) {
    //    var start = $(this).closest('tr').find('.startTime').val();
    //    var end = $(this).closest('tr').find('.endTime').val();
    //    s = start.split(':');
    //    e = end.split(':');
    //    min = e[1] - s[1];
    //    hour_carry = 0;
    //    if (min < 0) {
    //        min += 60;
    //        hour_carry += 1;
    //    }
    //    hour = e[0] - s[0] - hour_carry;
    //    min = ((min / 60) * 100).toString();
    //    if ((start <= end) || end == '00:00') {
    //        if (hour != undefined && hour != NaN && hour > 0)
    //            $(this).closest('tr').find('.empHours').val(hour);
    //    }
    //    else {
    //        toastr.info("Please select valid end time!.", "Validation");
    //        /*$(this).closest('tr').find('.endTime').focus();*/
    //    }

    //});

    //var hasendFired = false;
    //$(document).on("blur", ".endTime", function (e) {
    //    //if (!hasendFired) {
    //    //    hasendFired = true;
    //    var start = $(this).closest('tr').find('.startTime').val();
    //    var end = $(this).closest('tr').find('.endTime').val();
    //    s = convertTime12to24(start).split(':');
    //    e = convertTime12to24(end).split(':');
    //    min = e[1] - s[1];
    //    hour_carry = 0;
    //    if (min < 0) {
    //        min += 60;
    //        hour_carry += 1;
    //    }
    //    hour = e[0] - s[0] - hour_carry;
    //    min = ((min / 60) * 100).toString();
    //    if ((convertTime12to24(start) <= convertTime12to24(end)) || end == "") {
    //        if (hour != undefined && hour != NaN) {
    //            $(this).closest('tr').find('.empHours').val(Math.abs(hour));
    //            CalculationTax(this);
    //        }
    //    }
    //    else {
    //        toastr.info("End time cannot be greater than 12:00 AM or less than start time.", "Validation");
    //        $(this).closest('tr').find('.endTime').val('');
    //        return false;
    //        /*$(this).closest('tr').find('.endTime').focus();*/
    //    }
    //    //}
    //});

    $(document).on("blur", ".endTime", function (e) {
        $('.empHours').trigger('blur');
    }).blur();

    $(document).on("blur", ".empHours", function (e) {
        var selectedText = $(this).closest('tr').find(".listEmpCharges option:selected").text();
        if (selectedText.toLowerCase().startsWith("daily")) {
            var employeeHours = parseFloat($(this).closest('tr').find('.NoOfHoursDay').val());
            var start = $(this).closest('tr').find('.startTime').val();
            var end = $(this).closest('tr').find('.endTime').val();
            s = convertTime12to24(start).split(':');
            e = convertTime12to24(end).split(':');
            min = e[1] - s[1];
            hour_carry = 0;
            if (min < 0) {
                min += 60;
                hour_carry += 1;
            }
            hour = e[0] - s[0] - hour_carry;
            if ((convertTime12to24(start) <= convertTime12to24(end)) || end == "") {
                if (hour != undefined && hour != NaN) {
                    if (hour > employeeHours) {
                        var endTimeStart = $(this).closest('tr').find('.endTime').val();
                        //$(this).closest('tr').find('.empHours').val(Math.abs(parseFloat($(this).closest('tr').find('.UsedHours').val()) - ActualHours));
                        var endTime = convertTime12to24($(this).closest('tr').find('.endTime').val(), (hour - employeeHours));
                        $(this).closest('tr').find('.endTime').val(formatTime(endTime));
                        var empName = $(this).closest('tr').find(".listEmployee :selected").text();
                        //Berlin Johnson's daily hour limit exceeded. Do you want to create a new line item for additional 5 hours?
                        if (confirm(empName + "'s daily hour limit exceeded. Do you want to create new line item for addition " + (hour - employeeHours) + " hours?")) {
                            //$(this).closest('tr').find('.empHours').val(Math.abs(parseFloat($(this).closest('tr').find('.UsedHours').val()) - ActualHours));
                            var object = {
                                EmployeeId: $(this).closest('tr').find('.listEmployee').val(),
                                EmployeeTitleId: $(this).closest('tr').find('.employeeTitle').val(),
                                UOMforCustomerAndVendorId: $(this).closest('tr').find('.listEmpCharges').val(),
                                Starttime: $(this).closest('tr').find('.endTime').val(),
                                Endtime: endTimeStart,
                                Hours: hour - employeeHours,
                                Rate: $(this).closest('tr').find('.employeeRate').val(),
                                Amount: (hour - employeeHours) * parseFloat($(this).closest('tr').find('.employeeRate').val())
                            }
                            var isProjectMarkup = $(this).closest('tr').find('.IsProjectMarkup').val();
                            var cusId = $("#CustomerId").val();
                            var _url = '/JobTicket/AddEmployeeOverTime';
                            $.ajax({
                                url: _url,
                                type: 'POST',
                                data: { model: object, jobTicketDetailId: 0, customerId: cusId, isProjectMarkup: isProjectMarkup, isDaily: true },
                                success: function (result) {
                                    $('#tblEmployee').append(result);
                                    $("#tblEmployee tr:last .startTime").css("display", "block")
                                    $("#tblEmployee tr:last .endTime").css("display", "block")
                                    $(".listEmployee").select2();
                                    $(".listEmpCharges").select2();

                                    $("#tblEmployee tr:last .listEmpCharges").attr("readonly", "readonly");
                                    $("#tblEmployee tr:last .employeeRate").trigger("change");
                                },
                                error: function (jqXHR) {
                                },
                                complete: function (jqXHR, status) {
                                }
                            });
                        }
                        else {
                            $(this).closest('tr').find(".listEmpCharges").val('');
                            $(this).closest('tr').find(".startTime").val('');
                            $(this).closest('tr').find(".endTime").val('');
                            $(this).closest('tr').find('.startTime').datetimepicker('destroy')
                            $(this).closest('tr').find('.endTime').datetimepicker('destroy')
                            $('.startTime').datetimepicker({
                                useCurrent: true,
                                format: "hh:mm A",
                            }).on('dp.change', function () {
                                StartTimePic(this);
                            });

                            $('.endTime').datetimepicker({
                                useCurrent: true,
                                format: "hh:mm A",
                            }).on('dp.change', function () {
                                EndTimePic(this);
                            });
                            $(this).closest('tr').find(".empHours").val(0.00);
                            $(this).closest('tr').find(".ttlItem").val(0.00);
                            $(this).closest('tr').find(".listEmpCharges").trigger('change');
                            $(this).closest('tr').find(".listEmpCharges").focus();
                        }
                    }
                }
            }
            return;
        }
        var totalEmpHour = parseFloat($(this).val()) + parseFloat($(this).closest('tr').find('.UsedHours').val());
        var ActualHours = parseFloat($(this).closest('tr').find('.TotalHours').val());
        var usedHours = parseFloat($(this).closest('tr').find('.UsedHours').val());

        if ($(this).closest('tr').find('.IsProjectMarkup').val() == 'true') {

            if (usedHours >= ActualHours) {
                $(this).closest('tr').find('.IsOverTime').val(true);
                $(this).closest('tr').find(".listEmployee option:selected").text("Hourly-Overtime");
                return;
            }

            if (totalEmpHour > ActualHours) {
                var endTimeStart = $(this).closest('tr').find('.endTime').val();
                $(this).closest('tr').find('.empHours').val(Math.abs(parseFloat($(this).closest('tr').find('.UsedHours').val()) - ActualHours).toFixed(2));
                var endTime = convertTime12to24($(this).closest('tr').find('.endTime').val(), (totalEmpHour - ActualHours));
                $(this).closest('tr').find('.endTime').val(formatTime(endTime));
                var empName = $(this).closest('tr').find(".listEmployee :selected").text();
                if (confirm(empName + "'s " + ActualHours + " hours kick in. Do you want to create new line item for addition " + (totalEmpHour - ActualHours) + " hours with overtime?")) {
                    $(this).closest('tr').find('.empHours').val(Math.abs(parseFloat($(this).closest('tr').find('.UsedHours').val()) - ActualHours).toFixed(2));
                    var object = {
                        EmployeeId: $(this).closest('tr').find('.listEmployee').val(),
                        EmployeeTitleId: $(this).closest('tr').find('.employeeTitle').val(),
                        UOMforCustomerAndVendorId: $(this).closest('tr').find('.listEmpCharges').val(),
                        Starttime: $(this).closest('tr').find('.endTime').val(),
                        Endtime: endTimeStart,
                        Hours: totalEmpHour - ActualHours,
                        Rate: $(this).closest('tr').find('.employeeRate').val(),
                        Amount: (totalEmpHour - ActualHours) * parseFloat($(this).closest('tr').find('.employeeRate').val())
                    }

                    var cusId = $("#CustomerId").val();
                    var _url = '/JobTicket/AddEmployeeOverTime';
                    $.ajax({
                        url: _url,
                        type: 'POST',
                        data: { model: object, jobTicketDetailId: 0, customerId: cusId, isProjectMarkup: isProjectMarkup },
                        success: function (result) {
                            $('#tblEmployee').append(result);
                            $("#tblEmployee tr:last .startTime").css("display", "block")
                            $("#tblEmployee tr:last .endTime").css("display", "block")
                            $(".listEmployee").select2();
                            $(".listEmpCharges").select2();

                            $("#tblEmployee tr:last .listEmpCharges").attr("readonly", "readonly");
                            $("#tblEmployee tr:last .employeeRate").trigger("change");

                            $('.startTime').datetimepicker({
                                useCurrent: true,
                                format: "hh:mm A",
                                //defaultDate: new Date()
                            }).on('dp.change', function () {
                                StartTimePic(this);
                            });

                            $('.endTime').datetimepicker({
                                useCurrent: true,
                                format: "hh:mm A",
                            }).on('dp.change', function () {
                                EndTimePic(this);
                            });
                        },
                        error: function (jqXHR) {
                        },
                        complete: function (jqXHR, status) {
                        }
                    });

                }
            }
        }
    });

    $("#tblEmployee tbody tr").each(function () {
        var selectedText = $(this).closest('tr').find(".listEmpCharges option:selected").text();
        if (selectedText.toLowerCase().startsWith("hourly") || selectedText.toLowerCase().startsWith("daily")) {

            $('.startTime').datetimepicker({
                useCurrent: true,
                format: "hh:mm A",
                //defaultDate: new Date()
            }).on('dp.change', function () {
                StartTimePic(this);
            });

            $('.endTime').datetimepicker({
                useCurrent: true,
                format: "hh:mm A",
            }).on('dp.change', function () {
                EndTimePic(this);
            });

            $(this).closest('tr').find('.startTime').css("display", "block")
            $(this).closest('tr').find('.endTime').css("display", "block")

        }
        else {
            $(this).closest('tr').find('.startTime').css("display", "none");
            $(this).closest('tr').find('.endTime').css("display", "none");
        }
    });

    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formJobTicket'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $(".multireadonly").css({ "pointer-events": "none" });
        $("#btnAddEmployee").css({ "pointer-events": "none" });
        $("#btnAddContractEmployee").css({ "pointer-events": "none" });
        //$("#btnAddFleet").css({ "pointer-events": "none" });
        $("#btnAssignAsset").css({ "pointer-events": "none" });
        $("#btnAddPerformanceReview").css({ "pointer-events": "none" });
        $("#tblEmployee").css({ "pointer-events": "none" });
        $("#tblContractEmployee").css({ "pointer-events": "none" });
        $("#tblFleet").css({ "pointer-events": "none" });

        $('button').prop('disabled', false);
    }

    //For Export CSV 
    //$("#btnExportCSV").click(function (e) {

    //    var dataSource = $("#InvoiceTrackerGrid").data("kendoGrid").dataSource;
    //    var filteredDataSource = new kendo.data.DataSource({
    //        data: dataSource.data(),
    //        filter: dataSource.filter()
    //    });

    //    filteredDataSource.read();
    //    var data = filteredDataSource.view();

    //    var result = "data:text/csv,";

    //    result += "<table><tr> <th>Service&nbsp;Date</th> <th>Cust.&nbsp;Invoice&nbsp;No</th> <th>Total&nbsp;Amount</th> <th>Invoice&nbsp;Date</th> <th>Open&nbsp;Ticket&nbsp;Date</th> <th>Open&nbsp;Invoice&nbsp;Date</th> <th>Due&nbsp;Date/Days&nbsp;Past&nbsp;Dues</th> <th>Status</th> <th>Customer&nbsp;Name</th> <th>Foreman&nbsp;Name</th></tr>";

    //    for (var i = 0; i < data.length; i++) {
    //        if (data[i].ServiceDate == null) {
    //            data[i].ServiceDate = " ";
    //        }
    //        if (data[i].InvoiceNo == null) {
    //            data[i].InvoiceNo = " ";
    //        }
    //        if (data[i].TotalAmount == null) {
    //            data[i].TotalAmount = " ";
    //        }
    //        if (data[i].InvoiceDate == null) {
    //            data[i].InvoiceDate = " ";
    //        }
    //        if (data[i].OpenTicketDate == null) {
    //            data[i].OpenTicketDate = " ";
    //        }
    //        if (data[i].OpenInvoiceDate == null) {
    //            data[i].OpenInvoiceDate = " ";
    //        }
    //        if (data[i].DueDate == null) {
    //            data[i].DueDate = " ";
    //        }
    //        if (data[i].PaidStatus == null) {
    //            data[i].PaidStatus = " ";
    //        }
    //        if (data[i].CustomerName == null) {
    //            data[i].CustomerName = " ";
    //        }
    //        if (data[i].CustomerForemanNames == null) {
    //            data[i].CustomerForemanNames = " ";
    //        }

    //        result += "<tr>";

    //        result += "<td>";
    //        result += kendo.format("{0:MM/dd/yyyy}", data[i].ServiceDate);
    //        result += "</td>";

    //        result += "<td>";
    //        result += data[i].InvoiceNo;
    //        result += "</td>";

    //        result += "<td>";
    //        result += data[i].TotalAmount;
    //        result += "</td>";

    //        result += "<td>";
    //        result += kendo.format("{0:MM/dd/yyyy}", data[i].InvoiceDate);
    //        result += "</td>";

    //        result += "<td>";
    //        result += kendo.format("{0:MM/dd/yyyy}", data[i].OpenTicketDate);
    //        result += "</td>";

    //        result += "<td>";
    //        result += kendo.format("{0:MM/dd/yyyy}", data[i].OpenInvoiceDate);
    //        result += "</td>";

    //        result += "<td>";
    //        result += kendo.format("{0:MM/dd/yyyy}", data[i].DueDate);
    //        result += "</td>";

    //        result += "<td>";
    //        result += data[i].PaidStatus;
    //        result += "</td>";

    //        result += "<td>";
    //        result += data[i].CustomerName;
    //        result += "</td>";

    //        result += "<td>";
    //        result += data[i].CustomerForemanNames;
    //        result += "</td>";

    //        result += "</tr>";
    //    }

    //    result += "</table>";
    //    if (window.navigator.msSaveBlob) {
    //        window.navigator.msSaveBlob(new Blob([result]), 'export.csv');
    //        //window.navigator.msSaveBlob(new Blob([result]), 'export.csv');
    //    } else {
    //        window.open(result);

    //    }

    //    e.preventDefault();
    //});

    /*GetPOList();*/
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });

    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    const JobTicketDocumentsViewModels = []; // Track uploaded images with RowId + ItemCodeId
    var fdata = new FormData();
    $(document).on('click', '.previewImage', function () {
        const fullPreview = document.getElementById('fullPreview');
        const coords = document.getElementById('fullPreviewCoords');
        const imgDiv = document.getElementById('forImg');

        // Clear previous image/address
        imgDiv.innerHTML = "";

        // Get data attributes from clicked image
        const lat = this.getAttribute('data-lat') || 'N/A';
        const lng = this.getAttribute('data-lng') || 'N/A';
        const crby = this.getAttribute('data-crby') || 'N/A';
        const cron = this.getAttribute('data-cron') || 'N/A';
        const country = this.getAttribute('data-country') || 'N/A';
        const cityStateZip = this.getAttribute('data-city-state-zip') || 'N/A';
        const streetAddress = this.getAttribute('data-street') || '';
        const timestamp = this.getAttribute('data-timestamp') || '';
        const isTimestamp = this.getAttribute('data-istimestamp') || '';

        // Create the image element with the original ID
        const img = document.createElement('img');
        img.id = "fullPreviewImage";
        img.src = this.src;
        img.style.width = "100%";
        img.style.height = "620px";
        img.style.display = "block";

        // Create address overlay
        const addressDiv = document.createElement('div');
        addressDiv.id = "addressPreview";
        addressDiv.style.position = "absolute";
        addressDiv.style.top = "10px";
        addressDiv.style.right = "10px";
        addressDiv.style.padding = "5px 10px";
        addressDiv.style.fontSize = "14px";
        addressDiv.style.zIndex = "2";
        addressDiv.style.color = "#ffffff";
        addressDiv.style.textShadow = "0 0 4px black";
        addressDiv.style.lineHeight = "1.5";
        addressDiv.style.whiteSpace = "pre-line";
        addressDiv.style.fontFamily = `"SF Pro Text", -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif`;

        if (country !== 'N/A') {
            if (isTimestamp == "Yes" || isTimestamp == "") {
                addressDiv.innerHTML = `${timestamp}<br/>` +
                    (streetAddress ? `${streetAddress}<br/>` : '') +
                    `${cityStateZip}<br/>${country}`;
                imgDiv.appendChild(addressDiv);
            }
        }

        imgDiv.appendChild(img);
        if (isTimestamp == "No") {
            coords.innerHTML = `Lat/Long: ${lat}/${lng}&nbsp;&nbsp;CreatedBy: ${crby}&nbsp;`
        } else {
            coords.innerHTML = `Lat/Long: ${lat}/${lng}&nbsp;&nbsp;CreatedBy: ${crby}&nbsp;&nbsp;CreatedOn: ${cron}`;
        }
        fullPreview.style.display = 'flex';
    });


    $(document).on('click', '#closePreview', function () {
        document.getElementById('fullPreview').style.display = 'none';
    });

    $('#fUpload').change(function () {
        (async function () {
            var files = $('#fUpload').prop("files");
            for (var i = 0; i < files.length; i++) {
                var file = files[i];
                if (!file) continue; // safe check

                var fileType = file.type.toLowerCase();
                if (!fileType && file.name.toLowerCase().endsWith('.heic')) {
                    fileType = 'image/heic';
                }
                if (!fileType && file.name.toLowerCase().endsWith('.heif')) {
                    fileType = 'image/heif';
                }
                if (fileType !== "image/heic" && fileType !== "image/heif" && fileType !== "image/png" && fileType !== "image/jpeg") {
                    alert("Only image files are allowed.");
                    continue;
                }
                if (fileType === "image/heic" || fileType === "image/heif") {
                    try {
                        const convertedBlob = await heic2any({
                            blob: file,
                            toType: "image/jpeg",
                            quality: 0.9
                        });
                        file = new File([convertedBlob], file.name.replace(/\.\w+$/, '.jpg'), { type: "image/jpeg" });
                    } catch (err) {
                        alert("Failed to convert HEIC/HEIF: " + err.message);
                        continue;
                    }
                }
                fileCollection.push(file);
                fdata.append(`JobTicketDocumentsViewModels[${fileCollection.length - 1}].file`, file);

                const previewURL = URL.createObjectURL(file);
                const index = fileCollection.length - 1;
                const createdBy = "N/A";
                const thumbHtml = `
                    <div class="img-box mtp5">
                        <a href="#" onClick="removeDiv(this, '0')" id="${file.name}" class="closeimg">
                            <i class="fas fa-times"></i>
                        </a>
                        <div class="file-img align-items-center d-flex text-center w-100">
                            <div>
                                <img class="previewImage" 
                                     src="${previewURL}" 
                                     alt="${file.name}" 
                                     style="max-width: 100%; max-height: 100%;" 
                                     loading="lazy"
                                     data-lat="${latitude}"
                                     data-lng="${longitude}"
                                     data-crby="${createdBy || 'N/A'}" 
                                     data-cron="${new Date().toLocaleString()}"
                                     data-street="${addre.streetAddress}"
                                     data-city-state-zip="${addre.cityStateZip}"
                                     data-country="${addre.country}"
                                     data-timestamp="${addre.formattedDate}" />
                            </div>
                        </div>
                        <div class="img-name">
                            <input type="text"
                                   name="JobTicketDocumentsViewModels[${index}].DisplayName"
                                   class="form-control DisplayName"
                                   value="${file.name}"
                                   placeholder="Enter display name" />
                        </div>
                        <input type="hidden" name="JobTicketDocumentsViewModels[${index}].FileName" value="${file.name}" class="FileName" />
                        <div class="pb-1 text-muted small px-2">
                            Lat/Long: ${latitude} / ${longitude}<br />
                            CreatedBy: ${createdBy}<br />
                            CreatedOn: ${new Date().toLocaleString()}
                        </div>
                    </div>`;
                $('#documents .browsebtn').before(thumbHtml);
            }
        })();
    });

    $('#singleDoc').change(function () {
        (async function () {
            var files = $('#singleDoc').prop("files");
            var file = files[0];
            if (!file) return; // safe check

            var fileType = file.type.toLowerCase();
            if (!fileType && file.name.toLowerCase().endsWith('.heic')) {
                fileType = 'image/heic';
            }
            if (!fileType && file.name.toLowerCase().endsWith('.heif')) {
                fileType = 'image/heif';
            }
            if (fileType !== "image/heic" && fileType !== "image/heif" && fileType !== "image/png" && fileType !== "image/jpeg") {
                alert("Only image files are allowed.");
                return;
            }
            if (fileType === 'image/heic' || fileType === 'image/heif') {
                try {
                    const convertedBlob = await heic2any({
                        blob: file,
                        toType: 'image/jpeg',
                        quality: 0.9
                    });
                    file = new File([convertedBlob], file.name.replace(/\.\w+$/, '.jpg'), { type: 'image/jpeg' });
                } catch (err) {
                    alert("Failed to convert HEIC/HEIF: " + err.message);
                    return;
                }
            }
            fileCollection.push(file);
            fdata.append(`JobTicketDocumentsViewModels[${fileCollection.length - 1}].file`, file);

            const previewURL = URL.createObjectURL(file);
            const index = fileCollection.length - 1;
            const createdBy = "N/A";
            const thumbHtml = `
<div class="img-box mtp5">
    <a href="#" onClick="removeDiv(this, '0')" id="${file.name}" class="closeimg">
        <i class="fas fa-times"></i>
    </a>
    <div class="file-img align-items-center d-flex text-center w-100">
        <div>
            <img class="previewImage" 
                 src="${previewURL}" 
                 alt="${file.name}" 
                 style="max-width: 100%; max-height: 100%;" 
                 loading="lazy"
                 data-lat="${latitude}"
                 data-lng="${longitude}"
                 data-crby="${createdBy}" 
                 data-cron="${new Date().toLocaleString()}"
                 data-street="${addre.streetAddress}"
                 data-city-state-zip="${addre.cityStateZip}"
                 data-country="${addre.country}"
                 data-timestamp="${addre.formattedDate}" />
        </div>
    </div>
    <div class="img-name">
        <input type="text"
               name="JobTicketDocumentsViewModels[${index}].DisplayName"
               class="form-control DisplayName"
               value="${file.name}"
               placeholder="Enter display name" />
    </div>
    <input type="hidden" name="JobTicketDocumentsViewModels[${index}].FileName" value="${file.name}" class="FileName" />
    <div class="pb-1 text-muted small px-2">
        Lat/Long: ${latitude} / ${longitude}<br />
        CreatedBy: ${createdBy}<br />
        CreatedOn: ${new Date().toLocaleString()}
    </div>
</div>`;

            $('#documents .browsebtn').before(thumbHtml);
        })();
    });
    var issaveAsDraft = false;
    var fdata = new FormData();
    //function removeDiv(that, Id) {
    //    if (Id !== undefined || Id === '0') {
    //        var fileNameToRemove = that.id;
    //        fileCollection = fileCollection.filter(function (file) {
    //            return file.name !== fileNameToRemove;
    //        });

    //        $(that).parent('div').remove();
    //        return;
    //    }
    //}

    $(document).on("click", "#IsSaveAsDraft", function () {
        issaveAsDraft = true;
    });

    $(document).on("submit", "#formJobTicket", function (e) {
        JobTicketValidation();
        e.preventDefault();
        var form = $(this);
        submitFormWithLocation(latitude, longitude);

        function submitFormWithLocation(lat, long) {

            form.ajaxSubmit({
                beforeSubmit: function (arr, $form, options) {
                    if (!form.valid()) {
                        return false;
                    }

                    PrepareSummary();
                    var grandTotalText = $("#lblGrandTotal").text();
                    var grandTotal = parseFloat(grandTotalText) || 0;
                    arr.push({ name: "TotalJobTicketAmount", value: grandTotal, type: "decimal" });
                    arr.push({ name: "IsSaveAsDraft", value: issaveAsDraft, type: "bool" });

                    var saveArrayIndex = 0;

                    $("#documents .img-box").each(function () {
                        if ($(this).find(".IsEdit").length > 0) {
                            var docid = $(this).find(".DocumentId").val();
                            var filename = $(this).find(".FileName").val();
                            var displayName = $(this).find(".DisplayName").val();
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].DocumentId", value: docid });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].FileName", value: filename });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Latitude", value: lat });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Longitude", value: long });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Street", value: addre.streetAddress ?? '' });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].CityStateZip", value: addre.cityStateZip ?? '' });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Country", value: addre.country ?? '' });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].FormattedDate", value: addre.formattedDate ?? '' });
                            arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].DisplayName", value: displayName });
                            saveArrayIndex++;
                        }
                    });

                    //var indexz = 0;

                    //$(".uploaded-images-list").each(function () {
                    //    var $container = $(this);
                    //    var containerId = $container.attr("id");
                    //    var match = containerId.match(/^images-container-(\d+)$/);
                    //    var svcIndex = match ? parseInt(match[1], 10) : null;

                    //    if (svcIndex === null) return;

                    //    if (!serviceImageIndexMap[svcIndex]) {
                    //        serviceImageIndexMap[svcIndex] = 0;
                    //    }
                    //    indexz=$container.find(".uploaded-img-box.IsEdit").length;
                    //    $container.find(".uploaded-img-box.IsEdit").each(function () {
                    //        var $box = $(this);
                    //        var imgIndex = serviceImageIndexMap[svcIndex];

                    //        var fullPath = $box.find("input[name$='.FileName']").val();
                    //        var fileName = fullPath ? fullPath.split('/').pop() : "";
                    //        var displayName = $box.find("input[name$='.DisplayName']").val();
                    //        var latitude = $box.find("input[name$='.Latitude']").val();
                    //        var longitude = $box.find("input[name$='.Longitude']").val();
                    //        var itemCodeId = $box.find("input[name$='.ItemCodeId']").val();
                    //        var purchaseOrderId = $box.find("input[name$='.PurchaseOrderId']").val();
                    //        var rowId = $box.find("input[name$='.RowId']").val();
                    //        var documentId = $box.find("input[name$='.DocumentId']").val();

                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].DocumentId`, value: documentId });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].FileName`, value: fileName });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].DisplayName`, value: displayName });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].Latitude`, value: latitude });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].Longitude`, value: longitude });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].ItemCodeId`, value: itemCodeId });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].PurchaseOrderId`, value: purchaseOrderId });
                    //        arr.push({ name: `JobTicketServiceDetailViewModels[${svcIndex}].UploadedImages[${imgIndex}].RowId`, value: rowId });

                    //        serviceImageIndexMap[svcIndex]++;
                    //    });
                    //});

                    var existingDocsCount = $("#documents .img-box").filter(function () {
                        return $(this).find(".IsEdit").length > 0;
                    }).length;

                    for (var i = 0; i < fileCollection.length; i++) {
                        var displayName = $("#documents .img-box").eq(i + existingDocsCount).find(".DisplayName").val();
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].file", value: fileCollection[i], type: "file" });
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Latitude", value: lat });
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Longitude", value: long });

                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Street", value: addre.streetAddress ?? '' });
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].CityStateZip", value: addre.cityStateZip ?? '' });
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].Country", value: addre.country ?? '' });
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].FormattedDate", value: addre.formattedDate ?? '' });
                        arr.push({ name: "JobTicketDocumentsViewModels[" + saveArrayIndex + "].DisplayName", value: displayName });
                        saveArrayIndex++;
                    }
                    //Inject UploadedImages for each Service line item
                    Object.keys(serviceFiles).forEach((index) => {
                        const files = serviceFiles[index];
                        const rowId = $(`#file-input-${index}`).data("rowid");
                        const poId = $(`#file-input-${index}`).data("poid");
                        const itemCodeId = getItemCodeIdByIndex(index);
                        const indexz = $(`#images-container-${index} .uploaded-img-box.IsEdit`).length;

                        files.forEach((file, imgIdx) => {
                            const $imgBox = $(`#images-container-${index} .img-box`).eq(imgIdx + indexz);

                            const displayName = $imgBox.find(".DisplayName").val() || file.name;

                            const isTimestamp = $imgBox.find(".isTimestamp").val();
                            arr.push({
                                name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].file`,
                                value: file,
                                type: "file"
                            });

                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].DisplayName`, value: displayName });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].ItemCodeId`, value: itemCodeId });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].PurchaseOrderId`, value: poId });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].RowId`, value: rowId });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].IsTimestamp`, value: isTimestamp });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].Latitude`, value: lat });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].Longitude`, value: long });

                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].Street`, value: addre.streetAddress ?? '' });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].CityStreetZip`, value: addre.cityStateZip ?? '' });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].Country`, value: addre.country ?? '' });
                            arr.push({ name: `JobTicketServiceDetailViewModels[${index}].UploadedImages[${imgIdx + indexz}].FormattedDate`, value: addre.formattedDate ?? '' });
                        });
                    });
                    $('#divLoading').show();
                    return true;
                },
                success: function (res) {
                    if (res.Code == 200) {
                        $('#divLoading').hide();
                        window.location.href = "Index?isListlocation=Yes&isApprovedTickets=-1";
                        toastr.success(res.Message, "Success");
                    } else {
                        $('#divLoading').hide();
                        toastr.error(res.Message, "Error");
                    }
                },
                Errors: function () {
                    $('#divLoading').hide();
                    toastr.error("Server get error response.", "Error");

                }
            });
        }
        let isValid = true;

        $('.image-upload-section').each(function () {
            const min = parseInt($(this).find('input[type="file"]').data("min")) || 0;
            const uploaded = $(this).find('img.thumbnail').length;

            if (uploaded < min) {
                isValid = false;
                //toastr.error(`Each line item must have at least ${min} image(s) uploaded.`);
            }
        });

        if (!isValid) {
            e.preventDefault();
        }
    });


    $(".projectDetail").hide();

    $(document).on("click", "#tabSummary", function (e) {
        PrepareSummary();
    });

    $(document).on("click", ".resp-tab-active", function (e) {
        if ($(this).text() == 'Summary') {
            PrepareSummary();
        }
    });

    function PrepareSummary() {

        let isRateVisible = $("th:contains('Rate ($)')").is(":visible");
        if (!isRateVisible) {
            isRateVisible = $("input.employeeRate").is(":visible");
        }
        let isTaxVisible = isRateVisible
        //if (!isTaxVisible) {
        //    isTaxVisible = $("input.IsTaxApply.chkMarkUpMV").is(":visible");
        //}
        let isTotalVisible = isRateVisible
        //if (!isTotalVisible) {
        //    isTotalVisible = $("input.ttlItem").is(":visible");
        //}

        console.log(isRateVisible, isTaxVisible, isTotalVisible);

        $('#tblEmployeesSumary tbody tr').html("");
        $(".mvempsummryrow").remove();
        var TotalTax = 0;
        var SubTotal = 0;

        $("#tblEmployee tbody tr").each(function () {
            var row = $(this);
            var Employee = {};
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Employee.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Employee.ItemClass = itemClassCell.text().trim();
            }
            var skillsSelect = row.find("td .listEmployee");
            var skillsETSelect = row.find("td .employeeTitle");
            var RateSelectText = row.find("td .listEmpCharges")
            Employee.Employee = skillsSelect.find(':selected').text();
            if (Employee.Employee == "" || Employee.Employee == undefined || Employee.Employee == "-- Select --") {
                if (Employee.Employee == "-- Select --" || Employee.Employee.length > 1000) {
                    Employee.Employee = "";
                }
                else
                    Employee.Employee = row.find("td").eq(1).html();
            }
            Employee.TitleName = skillsETSelect.find(':selected').text() == '-- Select --' ? "" : skillsETSelect.find(':selected').text();
            if (Employee.TitleName == "" || Employee.TitleName == undefined) {
                Employee.TitleName = row.find("td").eq(2).html();
                if (Employee.TitleName.length > 250) {
                    Employee.TitleName = "";
                }
            }
            Employee.Hours = row.find("td .empHours").val();
            if (Employee.Hours == "" || Employee.Hours == undefined) {
                Employee.Hours = row.find("td").eq(3).html();
            }
            Employee.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEmpCharges option:selected").text();*/
            if (Employee.RateType == "" || Employee.RateType == undefined || Employee.RateType == "- Type and select -") {
                Employee.RateType = row.find("td").eq(4).html();
                if (Employee.RateType == undefined || Employee.RateType.length > 1000) {
                    Employee.RateType = "";
                }
            }
            Employee.Rate = row.find("td .employeeRate").val();
            if (Employee.Rate == "" || Employee.Rate == undefined) {
                Employee.Rate = row.find("td").eq(5).html();
            }
            if (row.find(".IsTaxApply").is(":checked")) {
                Employee.Tax = row.find("td .lblTaxAmount").text();
                Employee.Tax = parseFloat(Employee.Tax.replace('$', '')).toFixed(3);
            }
            else
                Employee.Tax = '';
            Employee.StartTime = row.find("td .startTime").attr("style").includes("display: none;") == true ? "" : row.find("td .startTime").val();
            Employee.EndTime = row.find("td .endTime").attr("style").includes("display: none;") == true ? "" : row.find("td .endTime").val();// row.find("td .endTime").val();
            Employee.Total = row.find("td .ttlItem").val();
            if (Employee.Total == "" || Employee.Total == undefined) {
                Employee.Total = row.find("td").eq(7).html();
            }

            Employee.Note = row.find("td .note").val();
            if (Employee.Note == "" || Employee.Note == undefined) {
                Employee.Note = row.find("td").eq(8).html();
                if (Employee.Note == undefined || Employee.Note.length > 210) {
                    Employee.Note = "";
                }
            }
            if (Employee.Employee != '' && Employee.Employee != undefined) {
                var html = '';
                html = '<tr>' +
                    '<td>' + Employee.ItemClass + '</td>' +
                    '<td>' + Employee.Employee + '</td>' +
                    '<td>' + Employee.TitleName + '</td>' +
                    '<td>' + Employee.RateType + '</td>' +
                    '<td>' + Employee.StartTime + '</td>' +
                    '<td>' + Employee.EndTime + '</td>' +
                    '<td class="text-right">' + Employee.Hours + '</td>' +
                    (isRateVisible ? '<td class="text-right">' + parseFloat(Employee.Rate).toFixed(2) + '</td>' : '') +
                    (isTaxVisible ? '<td class="text-right">' + Employee.Tax + '</td>' : '') +
                    (isTotalVisible ? '<td class="text-right">' + parseFloat(Employee.Total).toFixed(2) + '</td>' : '') +
                    '<td>' + Employee.Note + '</td>' +
                    '</tr>';
                $('#tblEmployeesSumary').append(html);

                let mvhtml = `<div class="row mvempsummryrow">
                        <div class="col-12 col-sm-6 pt-2 mb-3">
                            <div class="table-column-head">Item Class</div>
                            <div class="table-column-content">${Employee.ItemClass}</div>
                        </div>
                        <div class="col-12 col-sm-6 pt-2 mb-3">
                            <div class="table-column-head">Employee</div>
                            <div class="table-column-content">${Employee.Employee}</div>
                        </div>
                        <div class="col-12 col-sm-6 pt-2 mb-3">
                            <div class="table-column-head">Title Name</div>
                            <div class="table-column-content">${Employee.TitleName}</div>
                        </div>
                        <div class="col-12 col-sm-6 mt-3 mt-sm-0">
                            <div class="table-column-head">UOM</div>
                            <div class="table-column-content">${Employee.RateType}</div>
                        </div>
                        <div class="col-12 col-sm-6">
                            <div class="table-column-head">Start Time</div>
                            <div class="table-column-content">${Employee.StartTime}</div>
                        </div>
                        <div class="col-12 col-sm-6">
                            <div class="table-column-head">End Time</div>
                            <div class="table-column-content">${Employee.EndTime}</div>
                        </div>
                        <div class="col-12 col-sm-6">
                            <div class="table-column-head">Quantity</div>
                            <div class="table-column-content">${Employee.Hours}</div>
                        </div>`;

                if (isRateVisible) {
                    mvhtml += `
                        <div class="col">
                            <div class="table-column-head">Rate ($)</div>
                            <div class="table-column-content">
                                ${parseFloat(Employee.Rate).toFixed(2)}
                            </div>
                        </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
                        <div class="col-auto d-flex align-items-center">
                            <div class="table-single-line">
                                <div class="row gutter-0">
                                    <div class="col-auto pt-1">Tax</div>
                                    <div class="col-auto text-left d-flex align-items-center ml-2">
                                        <label class="mb-0 ml-2">$ ${Employee.Tax}</label>
                                    </div>
                                </div>
                            </div>
                        </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
                        <div class="col-12 col-sm-12">
                            <div class="table-column-head">Total ($)</div>
                            <div class="table-column-content">
                                ${parseFloat(Employee.Total).toFixed(2)}
                            </div>
                        </div>`;
                }

                mvhtml += `</div>
                    <div class="row mvempsummryrow">
                        <div class="col">
                            <div class="table-column-head">Note</div>
                            <div class="table-column-content mb-0">
                                ${Employee.Note}
                            </div>
                        </div>
                    </div>`;

                $(".mvempsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtempsummaryhead").after(mvhtml);


                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Employee.Hours) * parseFloat(Employee.Rate));
            }
        });

        $("#mobileviewjtemp .container-fluid").each(function (index, element) {
            var row = $(this);

            var totalRows = $("#mobileviewjtemp .container-fluid").length;
            if (index < (totalRows / 2) + 1) {
                //return true;
            }

            var Employee = {};
            var skillsSelect = row.find(".listEmployee");
            var skillsETSelect = row.find(".employeeTitle");
            var RateSelectText = row.find(".listEmpCharges")
            Employee.Employee = skillsSelect.find(':selected').text();
            if (Employee.Employee == "" || Employee.Employee == undefined || Employee.Employee == "-- Select --") {
                if (Employee.Employee == "-- Select --" || Employee.Employee.length > 1000) {
                    Employee.Employee = "";
                }
                else
                    Employee.Employee = row.find(".EmployeeName").val();
            }
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Employee.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Employee.ItemClass = itemClassCell.text().trim();
            }
            Employee.TitleName = skillsETSelect.find(':selected').text() == '-- Select --' ? "" : skillsETSelect.find(':selected').text();
            if (Employee.TitleName == "" || Employee.TitleName == undefined) {
                Employee.TitleName = row.find(".EmployeeTitleName").val();
                if (Employee.TitleName == "" || Employee.TitleName == undefined) {
                    Employee.TitleName = row.find(".MileageSettingName").val();
                }
                if (Employee.TitleName == "" || Employee.TitleName == undefined) {
                    Employee.TitleName = row.find(".PerDiemName").val();
                }
            }
            Employee.Hours = row.find(".empHours").val();
            if (Employee.Hours == "" || Employee.Hours == undefined) {
                Employee.Hours = row.find("td").eq(2).html();
            }
            Employee.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEmpCharges option:selected").text();*/
            if (Employee.RateType == "" || Employee.RateType == undefined || Employee.RateType == "- Type and select -") {
                Employee.RateType = row.find("td").eq(3).html();
                if (Employee.RateType == undefined || Employee.RateType.length > 1000) {
                    Employee.RateType = "";
                }
            }
            if (isRateVisible) {
                Employee.Rate = row.find(".employeeRate").val();
                if (Employee.Rate == "" || Employee.Rate == undefined) {
                    Employee.Rate = row.find("td").eq(4).html();
                }
            }
            if (isTaxVisible) {
                if (row.find(".IsTaxApply").is(":checked")) {
                    Employee.Tax = row.find(".lblTaxAmount").text();
                    Employee.Tax = parseFloat(Employee.Tax.replace('$', '')).toFixed(3);
                }

                else
                    Employee.Tax = '';
            }
            Employee.StartTime = row.find(".startTime").attr("style").includes("display: none;") == true ? "" : row.find(".startTime").val();
            Employee.EndTime = row.find(".endTime").attr("style").includes("display: none;") == true ? "" : row.find(".endTime").val();// row.find("td .endTime").val();
            if (isTotalVisible) {
                Employee.Total = row.find(".ttlItem").val();
                if (Employee.Total == "" || Employee.Total == undefined) {
                    Employee.Total = row.find("td").eq(6).html();
                }
            }
            Employee.Note = row.find(".note").val();
            if (Employee.Note == "" || Employee.Note == undefined) {
                Employee.Note = row.find("td").eq(7).html();
                if (Employee.Note == undefined || Employee.Note.length > 210) {
                    Employee.Note = "";
                }
            }

            if (Employee.Employee != '' && Employee.Employee != undefined) {

                var mvhtml = `<div class="row mvempsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Employee.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Employee</div>
        <div class="table-column-content">${Employee.Employee}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Title Name</div>
        <div class="table-column-content">${Employee.TitleName}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Employee.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Start Time</div>
        <div class="table-column-content">${Employee.StartTime}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">End Time</div>
        <div class="table-column-content">${Employee.EndTime}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Employee.Hours}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Employee.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Employee.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Employee.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvempsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Employee.Note}</div>
    </div>
</div>`;
                $(".mvempsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtempsummaryhead").after(mvhtml);


                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Employee.Hours) * parseFloat(Employee.Rate));
            }
        });


        $('#tblEquipmentsSumary tbody tr').html("");
        $(".mvequipsummryrow").remove();
        $("#tblEquipments tbody tr").each(function () {
            var row = $(this);
            var Equipments = {};
            // Get Item Class name for display
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Equipments.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Equipments.ItemClass = itemClassCell.text().trim();
            }
            var skillsSelect = row.find("td .EquipmentsPOListIds");
            Equipments.POName = skillsSelect.find(':selected').text();
            if (Equipments.POName == "" || Equipments.POName == undefined || Equipments.POName == "-- Select --") {
                if (Equipments.POName == "-- Select --" || Equipments.POName.length > 1000) {
                    Equipments.POName = "";
                }
                else
                    Equipments.POName = row.find("td").eq(1).html();
            }
            var RateSelectText = row.find("td .listEquipCharges")
            //Equipments.Equipment = row.find("td").eq(1).html();
            Equipments.Quantity = row.find("td .qty").val();
            Equipments.IsMarkUp = row.find("td .IsMarkUp").is(":checked");
            Equipments.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Equipments.Tax = row.find("td .lblTaxAmount").text();
                Equipments.Tax = parseFloat(Equipments.Tax.replace('$', '')).toFixed(3);
            }
            else
                Equipments.Tax = '';

            /*Equipments.Tax = row.find("td .lblTaxAmount").text();*/
            Equipments.Rate = row.find("td .employeeRate").val();
            Equipments.Note = row.find("td .note").val();
            Equipments.Total = row.find("td .ttlItem").val();
            if (Equipments.POName != '' && Equipments.POName != undefined) {
                var html = '';
                html = '<tr>' +
                    '<td>' + Equipments.ItemClass + '</td>' +
                    '<td>' + Equipments.POName + '</td>' +
                    //'<td>' + Equipments.Equipment + '</td>' +
                    '<td>' + Equipments.IsMarkUp + '</td>' +
                    '<td>' + Equipments.RateType + '</td>' +
                    '<td class="text-right">' + Equipments.Quantity + '</td>' +
                    (isRateVisible ? '<td class="text-right">' + parseFloat(Equipments.Rate).toFixed(2) + '</td>' : '') +
                    (isTaxVisible ? '<td class="text-right">' + Equipments.Tax + '</td>' : '') +
                    (isTotalVisible ? '<td class="text-right">' + parseFloat(Equipments.Total).toFixed(2) + '</td>' : '') +
                    '<td>' + Equipments.Note + '</td>' +
                    '</tr>';

                $('#tblEquipmentsSumary').append(html);


                var mvhtml = `<div class="row mvequipsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Equipments.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Equipment</div>
        <div class="table-column-content">${Equipments.POName}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        <div class="table-column-content">${Equipments.IsMarkUp === true ? "Yes" : "No"}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Equipments.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Equipments.Quantity}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Equipments.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Equipments.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Equipments.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvequipsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Equipments.Note}</div>
    </div>
</div>`;
                $(".mvequipsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtequipsummaryhead").after(mvhtml);


                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Equipments.Quantity) * parseFloat(Equipments.Rate));
            }
        });

        $("#mobileviewjtequip .container-fluid").each(function (index, element) {
            var row = $(this);
            var totalRows = $("#mobileviewjtequip .container-fluid").length;
            if (index < (totalRows / 2) + 1) {
                return true;
            }
            var Equipments = {};
            var skillsSelect = row.find("#EquipmentsPOListIdsMV");
            Equipments.POName = skillsSelect.find(':selected').text();
            if (Equipments.POName == "" || Equipments.POName == undefined || Equipments.POName == "-- Select --") {
                if (Equipments.POName == "-- Select --" || Equipments.POName.length > 1000) {
                    Equipments.POName = "";
                }
                else
                    Equipments.POName = row.find(".POName").val();
            }
            var RateSelectText = row.find(".listEquipCharges")
            //Equipments.Equipment = row.find("td").eq(1).html();
            Equipments.Quantity = row.find(".qty").val();
            Equipments.IsMarkUp = row.find("IsMarkUp").is(":checked");
            Equipments.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Equipments.Tax = row.find("td .lblTaxAmount").text();
                Equipments.Tax = parseFloat(Equipments.Tax.replace('$', '')).toFixed(3);
            }
            else
                Equipments.Tax = '';

            /*Equipments.Tax = row.find("td .lblTaxAmount").text();*/
            Equipments.Rate = row.find(".employeeRate").val();
            Equipments.Note = row.find(".note").val();
            Equipments.Total = row.find(".ttlItem").val();
            if (Equipments.POName != '' && Equipments.POName != undefined) {
                var mvhtml = `<div class="row mvequipsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Equipments.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Equipment</div>
        <div class="table-column-content">${Equipments.POName}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        <div class="table-column-content">${Equipments.IsMarkUp === true ? "Yes" : "No"}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Equipments.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Equipments.Quantity}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Equipments.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Equipments.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Equipments.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvequipsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Equipments.Note}</div>
    </div>
</div>
<hr>`;

                $(".mvequipsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtequipsummaryhead").after(mvhtml);


                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Equipments.Quantity) * parseFloat(Equipments.Rate));
            }
        });

        $('#tblFleetSumary tbody tr').html("");
        $(".mvfleetsummryrow").remove('');
        $("#tblFleet tbody tr").each(function () {
            var row = $(this);
            var Fleet = {};
            // Get Item Class name for display
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Fleet.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Fleet.ItemClass = itemClassCell.text().trim();
            }
            var skillsSelect = row.find("td #FleetPOListIds");
            Fleet.POName = skillsSelect.find(':selected').text();
            if (Fleet.POName == "" || Fleet.POName == undefined || Fleet.POName == "-- Select --") {
                if (Fleet.POName == "-- Select --" || Fleet.POName.length > 1000) {
                    Fleet.POName = "";
                }
                else
                    Fleet.POName = row.find("td").eq(1).html();
            }
            //var skillsSelect = row.find("td .ddllistFleet");
            var skillsUOMSelect = row.find("td .listFleetCharges ");
            //Fleet.FleetName = skillsSelect.find(':selected').text();
            //if (Fleet.FleetName == "" || Fleet.FleetName == undefined || Fleet.FleetName == "-- Select --") {
            //    Fleet.FleetName = row.find("td").eq(0).html();
            //    if (Fleet.FleetName.length > 1000) {
            //        Fleet.FleetName = "";
            //    }
            //}
            Fleet.Hours = row.find("td .fleetHours").val();
            if (Fleet.Hours == "" || Fleet.Hours == undefined) {
                Fleet.Hours = row.find("td").eq(1).html();
            }
            Fleet.RateType = skillsUOMSelect.find(':selected').text() == '-- Select --' ? "" : skillsUOMSelect.find(':selected').text();
            Fleet.Rate = row.find("td .fleetRate").val();
            if (Fleet.Rate == "" || Fleet.Rate == undefined) {
                Fleet.Rate = row.find("td").eq(2).html();
            }
            /*Fleet.Tax = row.find("td .lblTaxAmount").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Fleet.Tax = row.find("td .lblTaxAmount").text();
                Fleet.Tax = parseFloat(Fleet.Tax.replace('$', '')).toFixed(3);
            }
            else
                Fleet.Tax = '';

            Fleet.IsMarkUp = row.find("td .IsMarkUp").is(":checked");

            Fleet.Total = row.find("td .ttlItem").val();
            if (Fleet.Total == "" || Fleet.Total == undefined) {
                Fleet.Total = row.find("td").eq(4).html();
            }

            Fleet.Note = row.find("td .note").val();
            if (Fleet.Note == "" || Fleet.Note == undefined) {
                Fleet.Note = row.find("td").eq(5).html()
                if (Fleet.Note.length > 210) {
                    Fleet.Note = "";
                }
            }

            if (Fleet.POName != '' && Fleet.POName != undefined) {
                var html = '';
                html = '<tr>' +
                    '<td>' + Fleet.POName + '</td>' +
                    //'<td>' + Fleet.FleetName + '</td>' +
                    '<td>' + Fleet.IsMarkUp + '</td>' +
                    '<td>' + Fleet.RateType + '</td>' +
                    '<td class="text-right">' + Fleet.Hours + '</td>' +
                    (isRateVisible ? '<td class="text-right">' + parseFloat(Fleet.Rate).toFixed(2) + '</td>' : '') +
                    (isTaxVisible ? '<td class="text-right">' + Fleet.Tax + '</td>' : '') +
                    (isTotalVisible ? '<td class="text-right">' + parseFloat(Fleet.Total).toFixed(2) + '</td>' : '') +
                    '<td>' + Fleet.Note + '</td>' +
                    '</tr>';
                $('#tblFleetSumary').append(html);

                var mvhtml = `<div class="row mvfleetsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Fleet.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Fleet</div>
        <div class="table-column-content">${Fleet.POName}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        <div class="table-column-content">${Fleet.IsMarkUp === true ? "Yes" : "No"}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Fleet.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Fleet.Hours}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Fleet.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Fleet.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Fleet.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvfleetsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Fleet.Note}</div>
    </div>
</div>`;
                $(".mvfleetsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtfleetsummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Fleet.Hours) * parseFloat(Fleet.Rate));
            }
        });

        $("#mobileviewjtfleet .container-fluid").each(function (index, element) {
            var row = $(this);
            var totalRows = $("#mobileviewjtfleet .container-fluid").length;
            if (!isMobileView) {
                if (index < (totalRows / 2) + 1) {
                    return true;
                }
            }
            var Fleet = {};
            var skillsSelect = row.find("#FleetPOListIds");
            Fleet.POName = skillsSelect.find(':selected').text();
            Fleet.ItemClass = row.find(".item-class-dropdown option:selected").text();

            if (Fleet.POName == "" || Fleet.POName == undefined || Fleet.POName == "-- Select --") {
                if (Fleet.POName == "-- Select --" || Fleet.POName.length > 1000) {
                    Fleet.POName = "";
                }
                else
                    Fleet.POName = row.find(".POName").val();
            }
            //var skillsSelect = row.find("td .ddllistFleet");
            var skillsUOMSelect = row.find(".listFleetCharges ");
            //Fleet.FleetName = skillsSelect.find(':selected').text();
            //if (Fleet.FleetName == "" || Fleet.FleetName == undefined || Fleet.FleetName == "-- Select --") {
            //    Fleet.FleetName = row.find("td").eq(0).html();
            //    if (Fleet.FleetName.length > 1000) {
            //        Fleet.FleetName = "";
            //    }
            //}
            Fleet.Hours = row.find(".fleetHours").val();
            if (Fleet.Hours == "" || Fleet.Hours == undefined) {
                Fleet.Hours = row.find("td").eq(1).html();
            }
            Fleet.RateType = skillsUOMSelect.find(':selected').text() == '-- Select --' ? "" : skillsUOMSelect.find(':selected').text();
            Fleet.Rate = row.find(".fleetRate").val();
            if (Fleet.Rate == "" || Fleet.Rate == undefined) {
                Fleet.Rate = row.find("td").eq(2).html();
            }
            /*Fleet.Tax = row.find("td .lblTaxAmount").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Fleet.Tax = row.find(".lblTaxAmount").text();
                Fleet.Tax = parseFloat(Fleet.Tax.replace('$', '')).toFixed(3);
            }
            else
                Fleet.Tax = '';

            Fleet.IsMarkUp = row.find(".IsMarkUp").is(":checked");

            Fleet.Total = row.find(".ttlItem").val();
            if (Fleet.Total == "" || Fleet.Total == undefined) {
                Fleet.Total = row.find("td").eq(4).html();
            }

            Fleet.Note = row.find(".note").val();
            if (Fleet.Note == "" || Fleet.Note == undefined) {
                Fleet.Note = row.find("td").eq(5).html()
                if (Fleet.Note == undefined || Fleet.Note.length > 210) {
                    Fleet.Note = "";
                }
            }

            if (Fleet.POName != '' && Fleet.POName != undefined) {
                var mvhtml = `<div class="row mvfleetsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Fleet.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Fleet</div>
        <div class="table-column-content">${Fleet.POName}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        <div class="table-column-content">${Fleet.IsMarkUp === true ? "Yes" : "No"}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Fleet.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Fleet.Hours}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Fleet.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Fleet.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Fleet.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvfleetsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Fleet.Note}</div>
    </div>
</div>
<hr>`;
                $(".mvfleetsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtfleetsummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Fleet.Hours) * parseFloat(Fleet.Rate));
            }
        });

        $('#tblHaulSumary tbody tr').html("");
        $(".mvhaulsummryrow").remove();
        $("#tblHaul tbody tr").each(function () {
            var row = $(this);
            var Haul = {};
            // Get Item Class name for display
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Haul.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Haul.ItemClass = itemClassCell.text().trim();
            }
            var skillsSelect = row.find("td #HaulPOListIds");
            Haul.POName = skillsSelect.find(':selected').text();
            if (Haul.POName == "" || Haul.POName == undefined || Haul.POName == "-- Select --") {
                if (Haul.POName == "-- Select --" || Haul.POName.length > 1000) {
                    Haul.POName = "";
                }
                else
                    Haul.POName = row.find("td").eq(1).html();
            }
            var RateSelectText = row.find("td .listEquipCharges")
            //Haul.Haul = row.find("td").eq(1).html();
            Haul.Quantity = row.find("td .qty").val();
            Haul.IsMarkUp = row.find("td .IsMarkUp").is(":checked");
            Haul.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Haul.Tax = row.find("td .lblTaxAmount").text();
                Haul.Tax = parseFloat(Haul.Tax.replace('$', '')).toFixed(3);
            }
            else
                Haul.Tax = '';

            /*Haul.Tax = row.find("td .lblTaxAmount").text();*/
            Haul.Rate = row.find("td .employeeRate").val();
            Haul.Note = row.find("td .note").val();
            Haul.Total = row.find("td .ttlItem").val();
            if (Haul.POName != '' && Haul.POName != undefined) {
                var html = '';
                html = '<tr>' +
                    '<td>' + Haul.POName + '</td>' +
                    //'<td>' + Haul.Haul + '</td>' +
                    '<td>' + Haul.IsMarkUp + '</td>' +
                    '<td>' + Haul.RateType + '</td>' +
                    '<td class="text-right">' + Haul.Quantity + '</td>' +
                    (isRateVisible ? '<td class="text-right">' + parseFloat(Haul.Rate).toFixed(2) + '</td>' : '') +
                    (isTaxVisible ? '<td class="text-right">' + Haul.Tax + '</td>' : '') +
                    (isTotalVisible ? '<td class="text-right">' + parseFloat(Haul.Total).toFixed(2) + '</td>' : '') +
                    '<td>' + Haul.Note + '</td>' +
                    '</tr>';
                $('#tblHaulSumary').append(html);


                var mvhtml = `<div class="row mvhaulsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Haul.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Haul</div>
        <div class="table-column-content">${Haul.POName}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        <div class="table-column-content">${Haul.IsMarkUp === true ? "Yes" : "No"}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Haul.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Haul.Quantity}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Haul.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Haul.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Haul.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvhaulsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Haul.Note}</div>
    </div>
</div><hr>`;
                $(".mvhaulsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjthaulsummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Haul.Quantity) * parseFloat(Haul.Rate));
            }
        });

        $("#mobileviewjthaul .container-fluid").each(function (index, element) {
            var row = $(this);
            var totalRows = $("#mobileviewjthaul .container-fluid").length;
            if (index < (totalRows / 2) + 1) {
                return true;
            }
            var Haul = {};
            var skillsSelect = row.find("#HaulPOListIds");
            Haul.POName = skillsSelect.find(':selected').text();
            if (Haul.POName == "" || Haul.POName == undefined || Haul.POName == "-- Select --") {
                if (Haul.POName == "-- Select --" || Haul.POName.length > 1000) {
                    Haul.POName = "";
                }
                else
                    Haul.POName = row.find(".POName").val();
            }
            var RateSelectText = row.find(".listEquipCharges")
            //Haul.Haul = row.find("td").eq(1).html();
            Haul.Quantity = row.find(".qty").val();
            Haul.IsMarkUp = row.find(".IsMarkUp").is(":checked");
            Haul.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Haul.Tax = row.find(".lblTaxAmount").text();
                Haul.Tax = parseFloat(Haul.Tax.replace('$', '')).toFixed(3);
            }
            else
                Haul.Tax = '';

            /*Haul.Tax = row.find("td .lblTaxAmount").text();*/
            Haul.Rate = row.find(".employeeRate").val();
            Haul.Note = row.find(".note").val();
            Haul.Total = row.find(".ttlItem").val();
            if (Haul.POName != '' && Haul.POName != undefined) {
                var mvhtml = `<div class="row mvhaulsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        <div class="table-column-content">${Haul.ItemClass}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Haul</div>
        <div class="table-column-content">${Haul.POName}</div>
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        <div class="table-column-content">${Haul.IsMarkUp == true ? "Yes" : "No"}</div>
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Haul.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Haul.Quantity}</div>
    </div>`;

                if (isRateVisible) {
                    mvhtml += `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Haul.Rate).toFixed(2)}</div>
    </div>`;
                }

                if (isTaxVisible) {
                    mvhtml += `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Haul.Tax}</label>
                </div>
            </div>
        </div>
    </div>`;
                }

                if (isTotalVisible) {
                    mvhtml += `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Haul.Total).toFixed(2)}</div>
    </div>`;
                }

                mvhtml += `
</div>
<div class="row mvhaulsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Haul.Note}</div>
    </div>
</div><hr>`;

                $(".mvhaulsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjthaulsummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Haul.Quantity) * parseFloat(Haul.Rate));
            }
        });

        $('#tblServicesSumary tbody tr').html("");
        $(".mvservicesummryrow").remove();
        $("#tblServices tbody tr").each(function () {
            var row = $(this);
            var Service = {};
            // Get Item Class name for display
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Service.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Service.ItemClass = itemClassCell.text().trim();
            }

            var skillsSelect = row.find("td .ServicesPOListIds");
            Service.POName = skillsSelect.find(':selected').text();
            if (Service.POName == "" || Service.POName == undefined || Service.POName == "-- Select --") {
                if (Service.POName == "-- Select --" || Service.POName.length > 1000) {
                    Service.POName = "";
                }
                else
                    Service.POName = row.find("td").eq(1).html();
            }
            var RateSelectText = row.find("td .listEquipCharges")
            //Service.Services = row.find("td").eq(1).html();
            Service.Quantity = row.find("td .qty").val();
            Service.IsMarkUp = row.find("td .IsMarkUp").is(":checked");
            Service.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Service.Tax = row.find("td .lblTaxAmount").text();
                Service.Tax = parseFloat(Service.Tax.replace('$', '')).toFixed(3);
            }
            else
                Service.Tax = '';

            /*Service.Tax = row.find("td .lblTaxAmount").text();*/
            Service.Rate = row.find("td .employeeRate").val();
            Service.Note = row.find("td .note").val();
            Service.Total = row.find("td .ttlItem").val();
            var Serviceindex = row.data('index');
            if (Service.POName != '' && Service.POName != undefined) {
                var html = '';
                var imageshtml = '';
                $(`#images-container-${Serviceindex} img`).each(function () {
                    imageshtml += `<div>${$(this).prop('outerHTML')}</div>`;
                });
                html = '<tr>' +
                    '<td>' + Service.ItemClass + '</td>' +
                    '<td>' + Service.POName + '</td>' +
                    //'<td>' + Service.Services + '</td>' +
                    //'<td>' + Service.IsMarkUp + '</td>' +
                    '<td>' + Service.RateType + '</td>' +
                    '<td class="text-right">' + Service.Quantity + '</td>' +
                    (isRateVisible ? '<td class="text-right">' + parseFloat(Service.Rate).toFixed(2) + '</td>' : '') +
                    (isTaxVisible ? '<td class="text-right">' + Service.Tax + '</td>' : '') +
                    (isTotalVisible ? '<td class="text-right">' + parseFloat(Service.Total).toFixed(2) + '</td>' : '') +
                    '<td>' + Service.Note + '</td>' +
                    '</tr>' +
                    '<tr>' +
                    '<td colspan="8" style="padding:5px;">' +
                    '<div class="table-column-head mb-2">Images</div>' +
                    `<div style="display:flex; gap:5px; flex-wrap:wrap;">${imageshtml}</div>` +
                    '</td>' +
                    '</tr>';

                $('#tblServicesSumary').append(html);
                SubTotal += parseFloat(Service.Total);
            }
        });

        $("#mobileviewjtservice .container-fluid").each(function (index, element) {
            var row = $(this);
            var totalRows = $("#mobileviewjtservice .container-fluid").length;
            if (index < (totalRows / 2) + 1) {
                //return true;
            }
            var Service = {};
            var skillsSelect = row.find(".ServicesPOListIds");
            var itemClassSelect = row.find(".item-class-dropdown");
            var Serviceindex = row.data('index');
            if (itemClassSelect.length > 0) {
                Service.ItemClass = itemClassSelect.find("option:selected").text();
            } else {
                Service.ItemClass = "";
            }
            Service.POName = skillsSelect.find(':selected').text();
            if (Service.POName == "" || Service.POName == undefined || Service.POName == "-- Select --") {
                if (Service.POName == "-- Select --" || Service.POName.length > 1000) {
                    Service.POName = "";
                }
                else
                    Service.POName = row.find(".POName").val();
            }
            var RateSelectText = row.find(".listEquipCharges")
            //Service.Services = row.find("td").eq(1).html();
            Service.Quantity = row.find(".qty").val();
            Service.IsMarkUp = row.find(".IsMarkUp").is(":checked");
            Service.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Service.Tax = row.find(".lblTaxAmount").text();
                Service.Tax = parseFloat(Service.Tax.replace('$', '')).toFixed(3);
            }
            else
                Service.Tax = '';

            /*Service.Tax = row.find("td .lblTaxAmount").text();*/
            Service.Rate = row.find(".employeeRate").val();
            Service.Note = row.find(".note").val();
            Service.Total = row.find(".ttlItem").val();
            if (Service.POName != '' && Service.POName != undefined) {
                var imageshtml = '';
                $(`#images-container-${Serviceindex} img`).each(function () {
                    imageshtml += `<div class="mr-2 mb-2" style="display:inline-block;">${$(this).prop('outerHTML')}</div>`;
                });
                var mvhtml = `<div class="row mvservicesummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        ${Service.ItemClass}
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Service</div>
        ${Service.POName}
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">${Service.RateType}</div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">${Service.Quantity}</div>
    </div>`
                mvhtml += `    ${isRateVisible ? `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">${parseFloat(Service.Rate).toFixed(2)}</div>
    </div>` : ''}
    ${isTaxVisible ? `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Service.Tax}</label>
                </div>
            </div>
        </div>
    </div>` : ''}
    ${isTotalVisible ? `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">${parseFloat(Service.Total).toFixed(2)}</div>
    </div>` : ''}`


                mvhtml += `
</div>
<div class="row mvservicesummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">${Service.Note}</div>
    </div>
</div>
<div class="row mt-3 mvservicesummryrow">
    <div class="col">
        <div class="table-column-head mb-2">Images</div>
        <div class="d-flex flex-wrap align-items-center">
            ${imageshtml}
        </div>
    </div>
</div><hr>`;
                $(".mvhaulsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtservicesummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal += parseFloat(Service.Total);
            }
        });

        $('#tblMaterialsSumary tbody tr').html("");
        $(".mvmaterialsummryrow").remove();
        $("#tblMaterial tbody tr").each(function () {
            var row = $(this);
            var Material = {};
            // Get Item Class name for display
            var itemClassCell = row.find("td").eq(0);
            if (itemClassCell.find("select").length > 0) {
                Material.ItemClass = itemClassCell.find("select option:selected").text();
            } else {
                Material.ItemClass = itemClassCell.text().trim();
            }
            var skillsSelect = row.find("td #MaterialPOListIds");
            Material.POName = skillsSelect.find(':selected').text();
            if (Material.POName == "" || Material.POName == undefined || Material.POName == "-- Select --") {
                if (Material.POName == "-- Select --" || Material.POName.length > 1000) {
                    Material.POName = "";
                }
                else
                    Material.POName = row.find("td").eq(1).html();
            }
            var RateSelectText = row.find("td .listEquipCharges")
            //Material.Material = row.find("td").eq(1).html();
            Material.Quantity = row.find("td .qty").val();
            Material.IsMarkUp = row.find("td .IsMarkUp").is(":checked");
            Material.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Material.Tax = row.find("td .lblTaxAmount").text();
                Material.Tax = parseFloat(Material.Tax.replace('$', '')).toFixed(3);
            }
            else
                Material.Tax = '';

            /*Material.Tax = row.find("td .lblTaxAmount").text();*/
            Material.Rate = row.find("td .employeeRate").val();
            Material.Note = row.find("td .note").val();
            Material.Total = row.find("td .ttlItem").val();
            if (Material.POName != '' && Material.POName != undefined) {
                var html = '';
                html = '<tr>' +
                    '<td>' + Material.POName + '</td>' +
                    //'<td>' + Material.Material + '</td>' +
                    '<td>' + Material.IsMarkUp + '</td>' +
                    '<td>' + Material.RateType + '</td>' +
                    '<td class="text-right">' + Material.Quantity + '</td>' +
                    (isRateVisible ? '<td class="text-right">' + parseFloat(Material.Rate).toFixed(2) + '</td>' : '') +
                    (isTaxVisible ? '<td class="text-right">' + Material.Tax + '</td>' : '') +
                    (isTotalVisible ? '<td class="text-right">' + parseFloat(Material.Total).toFixed(2) + '</td>' : '') +
                    '<td>' + Material.Note + '</td>' +
                    '</tr>';
                $('#tblMaterialsSumary').append(html);

                var mvhtml = `<div class="row mvmaterialsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        ${Material.ItemClass}
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Material</div>
        ${Material.POName}
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        ${Material.IsMarkUp == true ? "Yes" : "No"} 
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">
            ${Material.RateType}
        </div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">
            ${Material.Quantity}
        </div>
    </div>` +
                    (isRateVisible ? `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">
            ${parseFloat(Material.Rate).toFixed(2)}
        </div>
    </div>` : '') +
                    (isTaxVisible ? `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Material.Tax}</label>
                </div>
            </div>
        </div>
    </div>` : '') +
                    (isTotalVisible ? `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">
            ${parseFloat(Material.Total).toFixed(2)}
        </div>
    </div>` : '') + `
</div>
<div class="row mvmaterialsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">
            ${Material.Note}
        </div>
    </div>
</div><hr>`;
                $(".mvmaterialsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtmaterialsummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Material.Quantity) * parseFloat(Material.Rate));
            }
        });

        $("#mobileviewjtmaterial .container-fluid").each(function (index, element) {
            var row = $(this);
            var totalRows = $("#mobileviewjtmaterial .container-fluid").length;
            if (index < (totalRows / 2) + 1) {
                return true;
            }
            var Material = {};
            var skillsSelect = row.find("#MaterialPOListIds");
            Material.POName = skillsSelect.find(':selected').text();
            if (Material.POName == "" || Material.POName == undefined || Material.POName == "-- Select --") {
                if (Material.POName == "-- Select --" || Material.POName.length > 1000) {
                    Material.POName = "";
                }
                else
                    Material.POName = row.find(".POName").val();
            }
            var RateSelectText = row.find(".listEquipCharges")
            //Material.Material = row.find("td").eq(1).html();
            Material.Quantity = row.find(".qty").val();
            Material.IsMarkUp = row.find(".IsMarkUp").is(":checked");
            Material.RateType = RateSelectText.find(':selected').text() == '-- Select --' ? "" : RateSelectText.find(':selected').text(); /*$("td .listEquipCharges option:selected").text();*/ /*row.find("td .listEquipCharges option: selected").text();*/ /*$("td .listEquipCharges option:selected").text();*/

            if (row.find(".IsTaxApply").is(":checked")) {
                Material.Tax = row.find(".lblTaxAmount").text();
                Material.Tax = parseFloat(Material.Tax.replace('$', '')).toFixed(3);
            }
            else
                Material.Tax = '';

            /*Material.Tax = row.find("td .lblTaxAmount").text();*/
            Material.Rate = row.find(".employeeRate").val();
            Material.Note = row.find(".note").val();
            Material.Total = row.find(".ttlItem").val();
            if (Material.POName != '' && Material.POName != undefined) {
                var mvhtml = `<div class="row mvmaterialsummryrow">
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Item Class</div>
        ${Material.ItemClass}
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Material</div>
        ${Material.POName}
    </div>
    <div class="col-12 col-sm-6 pt-2 mb-3">
        <div class="table-column-head">Mark Up</div>
        ${Material.IsMarkUp == true ? "Yes" : "No"} 
    </div>
    <div class="col-12 col-sm-6 mt-3 mt-sm-0">
        <div class="table-column-head">UOM</div>
        <div class="table-column-content">
            ${Material.RateType}
        </div>
    </div>
    <div class="col-12 col-sm-6">
        <div class="table-column-head">Quantity</div>
        <div class="table-column-content">
            ${Material.Quantity}
        </div>
    </div>` +
                    (isRateVisible ? `
    <div class="col">
        <div class="table-column-head">Rate ($)</div>
        <div class="table-column-content">
            ${parseFloat(Material.Rate).toFixed(2)}
        </div>
    </div>` : '') +
                    (isTaxVisible ? `
    <div class="col-auto d-flex align-items-center">
        <div class="table-single-line">
            <div class="row gutter-0">
                <div class="col-auto pt-1">Tax</div>
                <div class="col-auto text-left d-flex align-items-center ml-2">
                    <label class="mb-0 ml-2">$ ${Material.Tax}</label>
                </div>
            </div>
        </div>
    </div>` : '') +
                    (isTotalVisible ? `
    <div class="col-12 col-sm-12">
        <div class="table-column-head">Total ($)</div>
        <div class="table-column-content">
            ${parseFloat(Material.Total).toFixed(2)}
        </div>
    </div>` : '') + `
</div>
<div class="row mvmaterialsummryrow">
    <div class="col">
        <div class="table-column-head">Note</div>
        <div class="table-column-content mb-0">
            ${Material.Note}
        </div>
    </div>
</div><hr>`;
                $(".mvmaterialsummryrow").each(function () {
                    if ($(this).next().is("hr") && $(this).is(":last-of-type")) {
                        $(this).next().remove(); // Remove the <hr> after the last .mvempsummryrow
                    }
                });
                $("#mobileviewjtmaterialsummaryhead").after(mvhtml);

                if (row.find(".IsTaxApply").is(":checked")) {
                    TotalTax = TotalTax + parseFloat(row.find(".txtTaxAmount").val())
                }
                SubTotal = SubTotal + (parseFloat(Material.Quantity) * parseFloat(Material.Rate));
            }
        });
        if (isTotalVisible) {
            console.log(typeof SubTotal, SubTotal);
            $("#lblTaxTotal").text((+TotalTax).toFixed(3));
            $("#lblSubTotal").text((+SubTotal).toFixed(2));
            $("#lblGrandTotal").text((TotalTax + SubTotal).toFixed(2));
            $("#TicketTotalHidden").val((TotalTax + SubTotal).toFixed(2));
        } else {
            $(".summaryHideWhenUser").hide();
        }
    }

    $(document).on("change", "#BillingTypeId", function (e) {
        projectList();

        //$('#ProjectId').val('');
        //$('#ProjectBidClassId').val(''); //new Code
        //$('#ProjectBidItemId').val('');

        var SelectedText = $(this).find(":selected").text();
        if (SelectedText != undefined && (SelectedText == "Bid" || SelectedText == "ChangeOrder")) {

            $(".projectDetail").show();
            if (SelectedText == "ChangeOrder") {
                $(".projectChangeDetail").show();
            }
            else {
                $(".projectChangeDetail").hide();
            }
        }
        else {
            $('#ProjectId').val('');
            $('#ProjectBidClassId').val(''); //new Code
            $('#ProjectBidItemId').val('');
            $(".projectDetail").hide();
            $('#LeaseLocationId').css('pointer-events', 'unset');
            $('#LeaseLocationId').attr('readonly', false);
        }
        if ($('#JobTicketId').val() == "00000000-0000-0000-0000-000000000000" || $('#JobTicketId').val() == "") {
            dvHidetblclearAll();
            dvHidetblclearAllCard();
        }
    });

    $("#BillingTypeId").trigger("change");

    $(document).on("change", "#ProjectId", function (e) {
        dvHidetblclearAll();
        dvHidetblclearAllCard();
        if ($(this).val() == '' || $(this).val() == undefined) {
            $("#ProjectBidClassId").empty();
            $("#ProjectBidClassId").append("<option value>-- Select --</option>");
            $("#ProjectBidItemId").empty();
            $("#ProjectBidItemId").append("<option value>-- Select --</option>");
            return;
        }
        var SelectedText = $("#BillingTypeId").find(":selected").text();
        if (SelectedText != undefined && SelectedText == "ChangeOrder") {
            var _url = '/JobTicket/FillChangeOrderDdl?projectId=' + $(this).val();
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#ProjectBidClassId").empty();
                        $("#ProjectBidClassId").append("<option value>-- Select --</option>");
                        $("#ProjectBidItemId").empty();
                        $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                        $("#ChangeOrderId").empty();
                        $("#ChangeOrderId").append("<option value>-- Select --</option>");
                        if (response.Data.ListOfChangeOrder.length > 0) {
                            for (var i = 0; i < response.Data.ListOfChangeOrder.length; i++) {
                                $("#ChangeOrderId").append("<option value='" + response.Data.ListOfChangeOrder[i].Value + "'>" + response.Data.ListOfChangeOrder[i].Text + "</option>");
                            }
                        }
                        if (response.Data.LeaseLocationId == undefined && response.Data.LeaseLocationId == '' && response.Data.LeaseLocationId == "00000000-0000-0000-0000-000000000000") {
                            $('#LeaseLocationId').css('pointer-events', 'unset');
                            $('#LeaseLocationId').attr('readonly', false);
                        }
                        else {
                            $("#LeaseLocationId").val(response.Data.LeaseLocationId.toUpperCase());
                            $('#LeaseLocationId').css('pointer-events', 'none');
                            $('#LeaseLocationId').attr('readonly', true);
                        }
                        GetAfeNumber();
                    } else {
                        $("#ProjectBidClassId").empty();
                        $("#ProjectBidClassId").append("<option value>-- Select --</option>");
                        $("#ProjectBidItemId").empty();
                        $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                        $("#ChangeOrderId").empty();
                        $("#ChangeOrderId").append("<option value>-- Select --</option>");
                    }
                },
                error: function () {
                }
            });
        }
        else {
            var _url = '/JobTicket/FillProjectBidClassDdl?projectId=' + $(this).val();
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#ProjectBidClassId").empty();
                        $("#ProjectBidClassId").append("<option value>-- Select --</option>");
                        $("#ProjectBidItemId").empty();
                        $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                        if (response.Data.ListOfBidClass.length > 0) {
                            for (var i = 0; i < response.Data.ListOfBidClass.length; i++) {
                                $("#ProjectBidClassId").append("<option value='" + response.Data.ListOfBidClass[i].Value + "'>" + response.Data.ListOfBidClass[i].Text + "</option>");
                            }
                        }
                        if (response.Data.LeaseLocationId == undefined && response.Data.LeaseLocationId == '' && response.Data.LeaseLocationId == "00000000-0000-0000-0000-000000000000") {
                            $('#LeaseLocationId').css('pointer-events', 'unset');
                            $('#LeaseLocationId').attr('readonly', false);
                        }
                        else {
                            $("#LeaseLocationId").val(response.Data.LeaseLocationId.toUpperCase());
                            $('#LeaseLocationId').css('pointer-events', 'none');
                            $('#LeaseLocationId').attr('readonly', true);
                        }
                        GetAfeNumber();
                    } else {
                        $("#ProjectBidClassId").empty();
                        $("#ProjectBidClassId").append("<option value>-- Select --</option>");
                        $("#ProjectBidItemId").empty();
                        $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                    }
                },
                error: function () {
                }
            });
        }

    });

    $(document).on("change", "#ChangeOrderId", function (e) {

        dvHidetblclearAll();
        dvHidetblclearAllCard();
        if ($(this).val() == '' || $(this).val() == undefined) {
            $("#ProjectBidClassId").empty();
            $("#ProjectBidClassId").append("<option value>-- Select --</option>");
            $("#ProjectBidItemId").empty();
            $("#ProjectBidItemId").append("<option value>-- Select --</option>");
            return;
        }
        var _url = '/JobTicket/FillChangeOrderBidClassDdl?changeOrderId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#ProjectBidClassId").empty();
                    $("#ProjectBidClassId").append("<option value>-- Select --</option>");
                    $("#ProjectBidItemId").empty();
                    $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                    if (response.Data.ListOfBidClass.length > 0) {
                        for (var i = 0; i < response.Data.ListOfBidClass.length; i++) {
                            $("#ProjectBidClassId").append("<option value='" + response.Data.ListOfBidClass[i].Value + "'>" + response.Data.ListOfBidClass[i].Text + "</option>");
                        }
                    }
                }
            },
            error: function () {
            }
        });

    });

    $(document).on("change", "#ProjectBidClassId", function (e) {
        if ($(this).val() == '' || $(this).val() == undefined) {
            $("#ProjectBidItemId").empty();
            $("#ProjectBidItemId").append("<option value>-- Select --</option>");
            return;
        }

        var SelectedText = $("#BillingTypeId").find(":selected").text();
        if (SelectedText != undefined && SelectedText == "ChangeOrder") {

            var _url = '/JobTicket/FillChangeOrderBidItemDdl?changeOrderId=' + $("#ChangeOrderId").val() + '&changeOrderBidClassId=' + $(this).val();
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#ProjectBidItemId").empty();
                        $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                        if (response.Data.length > 0) {
                            for (var i = 0; i < response.Data.length; i++) {
                                $("#ProjectBidItemId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                            }
                        }
                    }
                },
                error: function () {
                    //NotifyMsg("An error has occured!!!", "danger");
                }
            });
        }
        else {
            var _url = '/JobTicket/FillProjectBidItemDdl?projectId=' + $("#ProjectId").val() + '&projectBidClassId=' + $(this).val();
            $.ajax({
                url: _url,
                type: "Get",
                dataType: "json",
                traditional: true,
                contentType: "application/json; charset=utf-8",
                success: function (response, Status, xhr) {
                    if (response.Code == 200 && response.Data != undefined) {
                        $("#ProjectBidItemId").empty();
                        $("#ProjectBidItemId").append("<option value>-- Select --</option>");
                        if (response.Data.length > 0) {
                            for (var i = 0; i < response.Data.length; i++) {
                                $("#ProjectBidItemId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                            }
                        }
                    }
                },
                error: function () {
                    //NotifyMsg("An error has occured!!!", "danger");
                }
            });
        }

    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    gridLoadHideColumn();
    gridLoadHideColumnApproved();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#JobTicketGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

});

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#JobTicketGrid").data("kendoGrid");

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
                    url: '/JobTicket/ChangeApprovedStatus',
                    data: { jobTicketIdS: idSArr, approvedStatus: status },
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
        else if (status == "1") {
            if (!confirm('Are you sure, you want to Unapprove this Job Ticket?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(1);
                $("#lblReason").text("Unapprove Reason ")
                $("#modal-common .modal-title").text("Unapprove Reason");
                return;
            }
            status = 1;
            statusText = "Unapprove";
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Job Ticket.", "Validation");
    }
}

//function StartTimePic(that) {
//    var selectedText = $(that).closest('tr').find(".listEmpCharges option:selected").text();
//    if (selectedText.toLowerCase().startsWith("daily")) {
//        return;
//    }
//    var start = $(that).closest('tr').find('.startTime').val();
//    var end = $(that).closest('tr').find('.endTime').val();
//    if ((convertTime12to24(start) <= convertTime12to24(end)) || end == "") {
//        s = convertTime12to24(start).split(':');
//        e = convertTime12to24(end).split(':');
//        min = e[1] - s[1];
//        hour_carry = 0;
//        if (min < 0) {
//            min += 60;
//            hour_carry += 1;
//        }
//        hour = e[0] - s[0] - hour_carry;
//        if (hour != undefined && hour != NaN) {
//            $(that).closest('tr').find('.empHours').val((parseFloat(hour) + parseFloat(min) / 60).toFixed(2));
//            CalculationTax(that);
//        }
//    }
//    if (convertTime12to24(end) < convertTime12to24(start)) {
//        s = convertTime12to24(start).split(':');
//        e = convertTime12to24(end).split(':');
//        min = s[1];
//        hour_carry = 0;
//        if (min < 0) {
//            min += 60;
//            hour_carry += 1;
//        }
//        hour = 24 - s[0] - hour_carry;
//        var startHourMinutesDec = (parseFloat(hour) + parseFloat(min) / 60).toFixed(2);

//        if (isNaN(parseFloat(startHourMinutesDec)))
//            startHourMinutesDec = 0;

//        var secondEntryMinute = e[1];
//        var secondhour_carry = 0;
//        if (min < 0) {
//            min += 60;
//            seocndhour_carry += 1;
//        }
//        var secondEntryhour = e[0] - secondhour_carry;
//        var endHourMinutesDec = (parseFloat(secondEntryhour) + parseFloat(secondEntryMinute) / 60).toFixed(2);

//        if (isNaN(parseFloat(endHourMinutesDec)))
//            endHourMinutesDec = 0;

//        var finalQtyInDecimal = parseFloat(startHourMinutesDec) + parseFloat(endHourMinutesDec);

//        if (isNaN(parseFloat(finalQtyInDecimal)))
//            finalQtyInDecimal = 0;

//        if (parseFloat(finalQtyInDecimal) != undefined && parseFloat(finalQtyInDecimal) != NaN) {
//            $(that).closest('tr').find('.empHours').val(finalQtyInDecimal);
//            CalculationTax(that);
//        }
//    }
//    //else if ($(that).closest('tr').find('.endTime').val() != '') {
//    //    toastr.info("Please select valid start time!.", "Validation");
//    //    $(that).closest('tr').find('.startTime').val('');
//    //    return false;
//    //}
//}

//function EndTimePic(that) {
//    var selectedText = $(that).closest('tr').find(".listEmpCharges option:selected").text();
//    if (selectedText.toLowerCase().startsWith("daily")) {
//        $(that).closest('tr').find('.empHours').val(1);
//        CalculationTax(that);
//        return;
//    }
//    var start = $(that).closest('tr').find('.startTime').val();
//    var end = $(that).closest('tr').find('.endTime').val();
//    if ((convertTime12to24(start) <= convertTime12to24(end)) || end == "") {
//        s = convertTime12to24(start).split(':');
//        e = convertTime12to24(end).split(':');
//        min = e[1] - s[1];
//        hour_carry = 0;
//        if (min < 0) {
//            min += 60;
//            hour_carry += 1;
//        }
//        hour = e[0] - s[0] - hour_carry;
//        if (hour != undefined && hour != NaN) {
//            $(that).closest('tr').find('.empHours').val((parseFloat(hour) + parseFloat(min) / 60).toFixed(2));
//            CalculationTax(that);
//        }
//    }
//    if (convertTime12to24(end) < convertTime12to24(start)) {
//        s = convertTime12to24(start).split(':');
//        e = convertTime12to24(end).split(':');
//        min = s[1];
//        hour_carry = 0;
//        if (min < 0) {
//            min += 60;
//            hour_carry += 1;
//        }
//        hour = 24 - s[0] - hour_carry;
//        var startHourMinutesDec = (parseFloat(hour) + parseFloat(min) / 60).toFixed(2);

//        if (isNaN(parseFloat(startHourMinutesDec)))
//            startHourMinutesDec = 0;

//        var secondEntryMinute = e[1];
//        var secondhour_carry = 0;
//        if (min < 0) {
//            min += 60;
//            seocndhour_carry += 1;
//        }
//        var secondEntryhour = e[0] - secondhour_carry;
//        var endHourMinutesDec = (parseFloat(secondEntryhour) + parseFloat(secondEntryMinute) / 60).toFixed(2);

//        if (isNaN(parseFloat(endHourMinutesDec)))
//            endHourMinutesDec = 0;

//        var finalQtyInDecimal = parseFloat(startHourMinutesDec) + parseFloat(endHourMinutesDec);

//        if (isNaN(parseFloat(finalQtyInDecimal)))
//            finalQtyInDecimal = 0;

//        if (parseFloat(finalQtyInDecimal) != undefined && parseFloat(finalQtyInDecimal) != NaN) {
//            $(that).closest('tr').find('.empHours').val(finalQtyInDecimal);
//            CalculationTax(that);
//        }
//    }
//    //else {
//    //    toastr.info("End time cannot be greater than 12:00 AM or less than start time.", "Validation");
//    //    $(that).closest('tr').find('.endTime').val('');
//    //    return false;
//    //}
//}

function StartTimePic(that) {
    calculateTimeDifference(that);
}

function EndTimePic(that) {
    calculateTimeDifference(that);
}

function calculateTimeDifference(that) {
    var selectedText = $(that).closest('tr').find(".listEmpCharges option:selected").text();
    if (selectedText.toLowerCase().startsWith("daily")) {
        $(that).closest('tr').find('.empHours').val(1);
        CalculationTax(that);
        return;
    }
    var start = $(that).closest('tr').find('.startTime').val();
    var end = $(that).closest('tr').find('.endTime').val();

    if (start && end) {
        // Convert both times to 24-hour format
        var startTime = convertTime12to24(start);
        var endTime = convertTime12to24(end);

        // Parse times
        var startParts = startTime.split(':');
        var endParts = endTime.split(':');
        var startHour = parseInt(startParts[0]);
        var startMinute = parseInt(startParts[1]);
        var endHour = parseInt(endParts[0]);
        var endMinute = parseInt(endParts[1]);

        // If end time is less than start time, it means the end time is on the next day
        if (endHour < startHour || (endHour === startHour && endMinute < startMinute)) {
            endHour += 24; // Add 24 hours to end time
        }

        // Calculate the time difference
        var totalMinutes = (endHour * 60 + endMinute) - (startHour * 60 + startMinute);
        var hours = Math.floor(totalMinutes / 60);
        var minutes = totalMinutes % 60;

        // Convert to decimal
        var timeInDecimal = parseFloat(hours + (minutes / 60)).toFixed(2);
        $(that).closest('tr').find('.empHours').val(timeInDecimal);
        CalculationTax(that);
    }
}

function convertTime12to24(time12h, toRemove = 0) {
    const [time, modifier] = time12h.split(' ');
    let [hours, minutes] = time.split(':');

    // Convert 12 AM/PM to 00 for 24-hour format
    if (hours === '12') {
        hours = '00';
    }

    // Convert PM times to 24-hour format
    if (modifier === 'PM') {
        hours = parseInt(hours, 10) + 12;
    }

    // Convert time to total minutes
    let totalMinutes = (parseInt(hours) * 60) + parseInt(minutes);

    if (toRemove != 0) {
        // Split the decimal part of toRemove into hours and minutes
        let decimalHours = parseFloat(toRemove);
        let hoursToRemove = Math.floor(decimalHours);  // Get the integer part (hours)
        let minutesToRemove = Math.round((decimalHours - hoursToRemove) * 60);  // Convert decimal part to minutes

        // Subtract the hours and minutes
        totalMinutes -= (hoursToRemove * 60 + minutesToRemove);

        // Adjust for negative time (if we go past midnight)
        if (totalMinutes < 0) {
            totalMinutes = 1440 + totalMinutes;  // 1440 = 24 * 60 (total minutes in a day)
        }
    }

    // Convert total minutes back to hours and minutes
    hours = Math.floor(totalMinutes / 60);
    minutes = totalMinutes % 60;

    // Format the hours and minutes to always have two digits
    return `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}`;
}

$(function () {
    $('#datetimentecker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function projectList() {
    var proId = $("#ProjectId").val();
    var ChangeOrderId = $("#ChangeOrderId").val();
    var ProjectBidClassId = $("#ProjectBidClassId").val();
    var ProjectBidItemId = $("#ProjectBidItemId").val();

    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        //toastr.error("Please select Customer", "error");
        return;
    }
    var type = 'B';
    var SelectedText = $("#BillingTypeId").find(":selected").text();
    if (SelectedText == "ChangeOrder") {
        type = 'C';
    }
    else {
        type = 'B';
    }

    var _url = '/JobTicket/FillProject?custId=' + cusId + '&type=' + type;
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#ProjectId").empty();
                $("#ProjectId").append("<option value>-- Select --</option>");
                //$("#ProjectBidClassId").empty();
                //$("#ProjectBidClassId").append("<option value>-- Select --</option>");
                //$("#ProjectBidItemId").empty();
                //$("#ProjectBidItemId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#ProjectId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                }
            }
            $("#ProjectId").val(proId);
            $("#ChangeOrderId").val(ChangeOrderId);
            $("#ProjectBidClassId").val(ProjectBidClassId);
            $("#ProjectBidItemId").val(ProjectBidItemId);
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });
}

function ReceivePaymentValidation() {
    $("#formRecievePayment").validate({
        rules: {
            CustomerId: { required: true },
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

function ReadParamTransportJob() {
    var SearchText = document.getElementById('SearchText1').value;
    var IsApprovedTickets = document.getElementById('hdnApprovedTicketsId').value;
    return {
        SearchText: SearchText,
        IsApprovedTickets: IsApprovedTickets,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$("#columname").selectpicker({
    liveSearch: true
});

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/JobTicket/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchInvoiceTracker() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#InvoiceTrackerGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchInvoiceTracker();
    }
});

function ClearSearchInvoiceTrackor() {
    $("#SearchText").val('');
    ClearAllFilters("InvoiceTrackerGrid");
}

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

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $('.listFleetCharges').each(function () {
        var uomVal = $(this).val();
        if (uomVal && uomVal !== '' && uomVal !== '-- Select --') {
            SetFleetRate(this); // Manually trigger rate assignment
        }
    });

    $("#tblFleet tbody tr").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listFleetCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listFleetCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listFleetCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listFleetCharges').select2('enable', true);
            }
            else {
                row.find('.listFleetCharges').select2('enable', true);
            }
        }
    });

    $('.listFleetCharges').each(function () {
        var uomVal = $(this).val();
        if (uomVal && uomVal !== '' && uomVal !== '-- Select --') {
            SetFleetRate(this); // Trigger rate calculation
        }
    });

    $("#tblEquipments tbody tr").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#tblHaul tbody tr").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#tblServices tbody tr").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#tblMaterial tbody tr").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#mobileviewjtfleet .container-fluid").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listFleetCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listFleetCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listFleetCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listFleetCharges').select2('enable', true);
            }
            else {
                row.find('.listFleetCharges').select2('enable', true);
            }
        }
    });

    $("#mobileviewjtequip .container-fluid").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#mobileviewjthaul .container-fluid").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#mobileviewjtservice .container-fluid").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    $("#mobileviewjtmaterial .container-fluid").each(function () {
        var row = $(this);
        var UOMId;
        var UOMName;
        if (row.find(".IsMarkUp").is(":checked") == true || row.find(".IsMarkUp").is(":disabled")) {
            row.find('.listEquipCharges').select2();
            UOMId = row.find(".POUOMforCustomerAndVendorId").val();
            UOMName = row.find(".POUOMforCustomerAndVendorName").val();
            if (UOMId != '00000000-0000-0000-0000-000000000000') {
                row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + UOMId + "'>" + UOMName + "</option>");
                row.find('.listEquipCharges').val(UOMId);
                row.find('.UOMforCustomerAndVendorId').val(UOMId);
                row.find('.listEquipCharges').select2('enable', true);
            }
            else {
                row.find('.listEquipCharges').select2('enable', true);
            }
        }
    });

    function areAllCustomerssSame(array) {
        return array.every(item => item === array[0]);
    }

    $("#btnGenerateInvoice").click(function () {
        var idArr = [];
        var Customers = [];
        var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            Customers.push(dataItem.CustomerName);
            idArr.push(dataItem.id);
        });

        var _url = '/JobTicket/GetCustInvType';
        if (idArr.length > 0) {
            if (!areAllCustomerssSame(Customers)) {
                toastr.info("Customer should be same when generating an invoice.", "Validation");
                return;
            }
            /*  if (confirm("Are you sure you want to Generate Invoice?")) {*/

            $.ajax({
                url: _url,
                type: 'POST',
                data: { idcustname: Customers[0] },
                success: function (res) {
                    if (res.Data != null && res.Data != undefined) {
                        $("#GenerateInvoiceType").modal('show');
                        $("#GenerateInvoiceType #hdnJobTIds").val(idArr);
                        $("#GenerateInvoiceType .modal-title").html("Invoice Type");
                        $('#ddlInvType').val(res.Data.Data);
                        $('#IsMultiple').val(false);
                    }
                },
                error: function () {
                }
            });


            /*}*/
        }
        else {
            toastr.info("Please select at least one Job Ticket.", "Validation");
        }
    });

    $("#btnGenerateInvoiceMultple").click(function () {
        var idArr = [];
        var Customers = [];
        var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            Customers.push(dataItem.CustomerName);
            idArr.push(dataItem.id);
        });

        var _url = '/JobTicket/GetCustInvType';
        if (idArr.length > 0) {
            //if (!areAllCustomerssSame(Customers)) {
            //    toastr.info("Customer should be same when generating an invoice.", "Validation");
            //    return;
            //}
            /*  if (confirm("Are you sure you want to Generate Invoice?")) {*/

            $.ajax({
                url: _url,
                type: 'POST',
                data: { idcustname: Customers[0] },
                success: function (res) {
                    if (res.Data != null && res.Data != undefined) {
                        $("#GenerateInvoiceType").modal('show');
                        $("#GenerateInvoiceType #hdnJobTIds").val(idArr);
                        $("#GenerateInvoiceType .modal-title").html("Invoice Type");
                        $('#ddlInvType').val(res.Data.Data);
                        $('#IsMultiple').val(true);
                    }
                },
                error: function () {
                }
            });


            /*}*/
        }
        else {
            toastr.info("Please select at least one Job Ticket.", "Validation");
        }
    });

    ////$("#btnCmndGeberateInvoice").click(function () {
    ////    var idArr = [];
    ////    var Customers = [];
    ////    var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");

    ////    grid.tbody.find("input:checked").closest("tr").each(function (index) {
    ////        var row = $(this);
    ////        var grid = row.closest(".k-grid").data("kendoGrid");
    ////        var dataItem = grid.dataItem(row);
    ////        Customers.push(dataItem.CustomerName);
    ////        idArr.push(dataItem.id);
    ////    });
    ////    /*var _url = '/JobTicket/CombinedGenerateInvoice';*/
    ////    var _url = '/JobTicket/GenertaeInvoice';
    ////    if (idArr.length > 0) {
    ////        if (!areAllCustomerssSame(Customers)) {
    ////            toastr.info("Customer should be same when generating an invoice.", "Validation");
    ////            return;
    ////        }
    ////        if (idArr.length == 1) {
    ////            toastr.info("Please select more than one Job Ticket.", "Validation");
    ////            return;
    ////        }
    ////        if (confirm("Are you sure you want to Generate Combine Invoice?")) {
    ////            $.ajax({
    ////                url: _url,
    ////                type: 'POST',
    ////                /*dataType: 'json',*/
    ////                data: { IdList: idArr },
    ////                success: function (res) {
    ////                    /* if (res.Code == 200) {*/
    ////                    $(".content-topspace").html('');
    ////                    $(".content-topspace").html(res);
    ////                    $('.datetimepickerInvoiceDate').datetimepicker({
    ////                        useCurrent: false,
    ////                        format: 'MM/DD/YYYY'
    ////                    });
    ////                    $('.datetimepickerDueDate').datetimepicker({
    ////                        useCurrent: false,
    ////                        format: 'MM/DD/YYYY'
    ////                    });
    ////                    //toastr.success(res.Message, "Success");
    ////                    //$('#ApprovedJobTicketGrid').data('kendoGrid').dataSource.read();
    ////                    //} else {
    ////                    //    toastr.error(res.Message, "Success");
    ////                    //}
    ////                },
    ////                error: function () {
    ////                    /*toastr.error("Error while inserting data", "error");*/
    ////                }
    ////            });
    ////        }
    ////    }
    ////    else {
    ////        toastr.info("Please select at least one Job Ticket.", "Validation");
    ////    }
    ////});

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

    $(document).on("change", "#CustomTaxRatesId", function (e) {
        var tax = 0;
        var element = $(this).find('option:selected');
        tax = element.attr("attr-Tax");
        if (tax != undefined && tax != null)
            $("#TaxPercentage").val(tax);
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#JobTicketGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Service Date", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Ticket #", ColumnName)) {
            grid.showColumn("JobTicketNo");
        }
        else {
            grid.hideColumn("JobTicketNo");
        }
        if (findValueInArray("Customer Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatusText");
        }
        else {
            grid.hideColumn("ApprovedStatusText");
        }
        if (findValueInArray("Ordered By", ColumnName)) {
            grid.showColumn("CreatedByName");
        }
        else {
            grid.hideColumn("CreatedByName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Lease", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("AFE", ColumnName)) {
            grid.showColumn("AFENumber");
        }
        else {
            grid.hideColumn("AFENumber");
        }
        if (findValueInArray("Ticket Total ($)", ColumnName)) {
            grid.showColumn("InvoiceTotal");
        }
        else {
            grid.hideColumn("InvoiceTotal");
        }
        //if (findValueInArray("Invoice #", ColumnName)) {
        //    grid.showColumn("InvoiceNo");
        //}
        //else {
        //    grid.hideColumn("InvoiceNo");
        //}
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNos");
        }
        else {
            grid.hideColumn("InvoiceNos");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingTypeName");
        }
        else {
            grid.hideColumn("BillingTypeName");
        }
        if (findValueInArray("Job Type", ColumnName)) {
            grid.showColumn("JobClassTypeName");
        }
        else {
            grid.hideColumn("JobClassTypeName");
        }
    });

    $(document).on("change", "#columnameApproved", function (e) {
        var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
        var ColumnName = $("#columnameApproved").val();
        if (findValueInArray("Service Date", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Ticket #", ColumnName)) {
            grid.showColumn("JobTicketNo");
        }
        else {
            grid.hideColumn("JobTicketNo");
        }
        if (findValueInArray("Customer Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatusText");
        }
        else {
            grid.hideColumn("ApprovedStatusText");
        }
        if (findValueInArray("Ordered By", ColumnName)) {
            grid.showColumn("CreatedByName");
        }
        else {
            grid.hideColumn("CreatedByName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Lease", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("AFE", ColumnName)) {
            grid.showColumn("AFENumber");
        }
        else {
            grid.hideColumn("AFENumber");
        }
        if (findValueInArray("Ticket Total ($)", ColumnName)) {
            grid.showColumn("InvoiceTotal");
        }
        else {
            grid.hideColumn("InvoiceTotal");
        }
        //if (findValueInArray("Invoice #", ColumnName)) {
        //    grid.showColumn("InvoiceNo");
        //}
        //else {
        //    grid.hideColumn("InvoiceNo");
        //}
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNos");
        }
        else {
            grid.hideColumn("InvoiceNos");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingTypeName");
        }
        else {
            grid.hideColumn("BillingTypeName");
        }
        if (findValueInArray("Job Type", ColumnName)) {
            grid.showColumn("JobClassTypeName");
        }
        else {
            grid.hideColumn("JobClassTypeName");
        }
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(".item-class-dropdown").select2();
    $('.itemClassDropdown').each(function () {
        if ($(this).val()) {
            $(this).trigger('change');
        }
    });
});

function generateInvoice(e) {
    if ($('#ddlInvType').val() != "0") {
        var _url = '/JobTicket/GenertaeInvoice';
        var IsMulti = $('#IsMultiple').val();
        if ($('#IsMultiple').val() == true || $('#IsMultiple').val() == 'true') {
            _url = '/JobTicket/GenerateMultipleInvoices';
        }
        $.ajax({
            url: _url,
            type: 'POST',
            data: { IdList: $('#hdnJobTIds').val().split(','), InvType: $('#ddlInvType').val() },
            success: function (res) {
                var invtype = $('#ddlInvType').val();

                $("#GenerateInvoiceType").modal('hide');

                $("body").removeClass("modal-open");
                document.getElementsByTagName("body")[0].removeAttribute("style");

                $(".content-topspace").html('');
                $(".content-topspace").html(res);
                $('.datetimepickerInvoiceDate').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY'
                });
                $('.datetimepickerDueDate').datetimepicker({
                    useCurrent: false,
                    format: 'MM/DD/YYYY'
                });

                $('#InvoiceFileType').val(invtype);
                $('.hdnInvoiceFileType').val(invtype);
                $('#InvoiceFileType').attr("disabled", true);
                if (IsMulti != undefined && (IsMulti == true || IsMulti == 'true')) {
                    $(".MultipleInvoices").addClass("d-none");
                    $("#MainSection_1").removeClass("d-none");
                }
            },
            error: function () {
            }
        });
    } else {
        toastr.info("Please select at invoice type.", "Validation");
    }
}

function onDataBound(e) {
    var grid = this;
    grid.tbody.find("tr").each(function () {
        var dataItem = grid.dataItem(this);
        if (dataItem.InvoiceNos == '' && dataItem.IsItemDetailExist) {
        } else {
            $(this).find("td:first input[type='checkbox']").hide(); // Hide the checkbox in the first column
        }
    });
}

function gridSaveColumn() {
    var grid = $("#JobTicketGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'JobTicketId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'JobTicketId') {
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
        var _url = '/JobTicket/SaveGridColumnDynamic';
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
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function gridLoadHideColumn() {
    var _url = '/JobTicket/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#JobTicketGrid").data("kendoGrid");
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

                var grid = $("#JobTicketGrid").data("kendoGrid");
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

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}

function JobTicketStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JobTicketCustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketCustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JobTicketSupervisorFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketSupervisorFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JobTicketLeaseLocFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketLeaseLocFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JobTicketBillTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketBillTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JobTicketClassTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketClassTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JobTicketNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JTOrderByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JTOrderByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JTAFEFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JTAFEFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JTInvoiceFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/JTInvoiceFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchJobTicket() {
    if (document.getElementById('SearchText1').value != null && document.getElementById('SearchText1').value.trim() != '') {
        $("#JobTicketGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText1").keypress(function (event) {
    if (event.which == 13) {
        SearchJobTicket();
    }
});

function ClearSearch() {
    $("#SearchText1").val('');
    ClearAllFilters("JobTicketGrid");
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
                url: '/JobTicket/ChangeApprovedStatus',
                data: { jobTicketIdS: JobTicketId, approvedStatus: status },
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
    else if (status == "1") {
        if (!confirm('Are you sure, you want to Unapprove this Job Ticket?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(JobTicketId);
            $("#statusCode").val(1);
            $("#lblReason").text("Unapprove Reason ")
            $("#modal-common .modal-title").text("Unapprove Reason");
            return;
        }
        status = 1;
        statusText = "Unapprove";
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(JobTicketId);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

// SuperAdmin Reason In Reject
// This is Common Code for Jobticket And Invoice Approve/Reject
$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    if ($("#IsInvoice").val() != "" && $("#IsInvoice").val() == 'True') {
        $.ajax({
            type: "POST",
            url: '/JobTicket/InvoiceChangeApprovedStatus',
            data: { invIdS: IdS, approvedStatus: status, reason: txtReason },
            dataType: "json",
            success: function (res) {
                if (res.Code == 200) {
                    InvCommonGridRefresh();
                    toastr.success(res.Message, "Success");
                    InvClearCommonModal();
                } else if (res.Code == 300) {
                    InvCommonGridRefresh();
                    toastr.info(res.Message, "Info");
                    InvClearCommonModal();
                } else if (res.Code == 424) {
                    InvCommonGridRefresh();
                    toastr.error(res.Message, "Error");
                    InvClearCommonModal();
                }
                else {
                    toastr.error(res.Message, "Error");
                }
                $('.checkAllInvList').prop('checked', false);

            },
            error: function () {
                /*toastr.error("Error while inserting data", "Error");*/
            }
        });

    } else {

        $.ajax({
            type: "POST",
            url: '/JobTicket/ChangeApprovedStatus',
            data: { jobTicketIdS: IdS, approvedStatus: status, reason: txtReason },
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
                    ClearCommonModal();
                }
                $('.checkAllJTList').prop('checked', false);

            },
            error: function () {
                /*toastr.error("Error while inserting data", "Error");*/
            }
        });
    }

});


function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#JobTicketGrid').data('kendoGrid').dataSource.read();
    $('#ApprovedJobTicketGrid').data('kendoGrid').dataSource.read();
}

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
async function getLocationAndGeocode() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(
            async function (position) {
                latitude = position.coords.latitude;
                longitude = position.coords.longitude;
                addre = await reverseGeocode(latitude, longitude);
            },
            async function (error) {
                latitude = 0;
                longitude = 0;
                addre = await reverseGeocode(latitude, longitude);
            }
        );
    } else {
        latitude = 0;
        longitude = 0;
        addre = await reverseGeocode(latitude, longitude);
    }
}

$(document).ready(function () {
    localStorage.clear();
    // Event logger
    window.triggeredEvents = [];

    const eventTypes = [
        'click', 'change', 'input', 'submit',
        'keydown', 'keyup', 'keypress',
        'mousedown', 'mouseup', 'mousemove',
        'touchstart', 'touchend', 'touchmove',
        'focus', 'blur'
    ];

    eventTypes.forEach(function (type) {
        $(document).on(type, '*', function (e) {
            window.triggeredEvents.push({
                type: e.type,
                target: e.target.tagName,
                id: e.target.id || null,
                class: e.target.className || null,
                timestamp: new Date().toISOString()
            });
        });
    });

    getLocationAndGeocode();
    //GetAfeNumber();
    GetTaxes();
    TriggerUOMRateCalculationOnLoad();
    $("#ItemClassId").change(function () {
        dvHidetblclearAll();
        dvHidetblclearAllCard();
    });

    $("#SupervisorId").change(function () {
        $('#tblEmployee tbody').html("");
        $('#mobileviewjtemp').html("");

    });

    $("#CustomerId").change(function () {
        GetAfeNumber();
        //OLD 26-5-023 GetPOList();
        dvHidetblclearAll();
        dvHidetblclearAllCard();
        /* projectList();*/
        $('#tblEmployee tbody').html("");
        $('#mobileviewjtemp').html("");
        //var cusId = $("#CustomerId").val();
        //var _url = '/JobTicket/GetAfeNumber';
        //$.ajax({
        //    url: _url,
        //    type: 'POST',
        //    dataType: 'json',
        //    data: { custId: cusId, leaseLocId: "00000000-0000-0000-0000-000000000000" },
        //    success: function (res) {
        //        if (res.Code == 200) {
        //            if (res.Data.ListOfCustomerForeman != undefined && res.Data.ListOfCustomerForeman != null) {
        //                $("#CustomerForemanId").empty();
        //                $("#CustomerForemanId").append("<option value>-- Select --</option>");
        //                if (res.Data.ListOfCustomerForeman.length > 0) {
        //                    for (var i = 0; i < res.Data.ListOfCustomerForeman.length; i++) {
        //                        $("#CustomerForemanId").append("<option value='" + res.Data.ListOfCustomerForeman[i].Value + "'>" + res.Data.ListOfCustomerForeman[i].Text + "</option>");
        //                    }
        //                    var custForemanId = $('.hdnCustomerForemanId').val();
        //                    if (custForemanId != undefined && custForemanId != "00000000-0000-0000-0000-000000000000")
        //                        $("#CustomerForemanId").val(custForemanId.toUpperCase());
        //                }
        //            }
        //        } else {
        //            //toastr.error("Error while get AFE Number data", "error");
        //        }
        //    },
        //    error: function () {
        //        /*toastr.error("Error while inserting data");*/
        //    }
        //});
    });

    $("#LeaseLocationId").change(function () {
        if ($(this).val() != undefined && $(this).val() != '') {
            // Invalidate AFE and service caches since Lease Location affects AFE results
            if (window.jobTicketCache) {
                const clearedCount = jobTicketCache.invalidate('afe_');
                const servicesClearedCount = jobTicketCache.invalidate('preloaded_services_');
                console.log(`🔄 AFE cache invalidation - Lease Location changed to: ${$(this).val()}`);
                console.log(`   └─ Cleared ${clearedCount} AFE cache entries`);
                console.log(`   └─ Cleared ${servicesClearedCount} service cache entries`);
            }

            GetAfeNumber();
        }
    });

    $("#JobClassTypeId").change(function () {
        dvHidetblclearAll();
        $('#tblEmployee tbody').html("");
        $('#mobileviewjtemp').html("");
        dvHidetblclearAllCard();

        // Invalidate AFE and service caches since Job Type affects AFE results
        if (window.jobTicketCache) {
            const clearedCount = jobTicketCache.invalidate('afe_');
            const servicesClearedCount = jobTicketCache.invalidate('preloaded_services_');
            console.log(`🔄 AFE cache invalidation - Job Type changed to: ${$("#JobClassTypeId option:selected").text()}`);
            console.log(`   └─ Cleared ${clearedCount} AFE cache entries`);
            console.log(`   └─ Cleared ${servicesClearedCount} service cache entries`);
        }

        GetAfeNumber();
    });

    $("#BillingTypeId").change(function () {
        // Invalidate AFE and service caches since Billing Type affects AFE results
        if (window.jobTicketCache) {
            const clearedCount = jobTicketCache.invalidate('afe_');
            const servicesClearedCount = jobTicketCache.invalidate('preloaded_services_');
            console.log(`🔄 AFE cache invalidation - Billing Type changed to: ${$("#BillingTypeId option:selected").text()}`);
            console.log(`   └─ Cleared ${clearedCount} AFE cache entries`);
            console.log(`   └─ Cleared ${servicesClearedCount} service cache entries`);
        }

        GetAfeNumber();
    });
    $("#btnAddEmployee").click(function () {
        var supId = $("#SupervisorId").val();
        var isMobileView = window.innerWidth < 768;
        var branchId = $("#BranchLocationId").val();
        var cusId = $("#CustomerId").val();
        var subCusId = $("#SubCustomerId").val();
        var itemClassIds = $("#ItemClassIds").val();
        var JobClassTypeId = $("#JobClassTypeId").val();
        var BillingTypeId = $("#BillingTypeId").val();
        var CustomerForemanId = $("#CustomerForemanId").val();
        if (branchId == undefined || branchId == "") {
            toastr.info("Please select Branch Location", "Validation");
            return;
        }
        if (supId == undefined || supId == "") {
            toastr.info("Please select Supervisor", "Validation");
            return;
        }
        if (cusId == undefined || cusId == "") {
            toastr.info("Please select Customer", "Validation");
            return;
        }
        if (subCusId == undefined || subCusId == "") {
            toastr.info("Please select SubCustomer", "Validation");
            return;
        }
        if (itemClassIds == undefined || itemClassIds == "" || itemClassIds == null) {
            toastr.info("Please select Item Class", "Validation");
            return;
        }
        if (JobClassTypeId == undefined || JobClassTypeId == "") {
            toastr.info("Please select Job Type", "Validation");
            return;
        }
        if (BillingTypeId == undefined || BillingTypeId == "") {
            toastr.info("Please select Billing Type", "Validation");
            return;
        }
        if (CustomerForemanId == undefined || CustomerForemanId == "") {
            toastr.info("Please select Customer Representative", "Validation");
            return;
        }
        if ($("#tblEmployee tr:last .listEmployee").val() == '') {
            toastr.info("Please select employee.", "Validation");
            return;
        }
        if ($("#tblEmployee tr:last .employeeTitle").val() == '') {
            toastr.info("Please select item or perdiem.", "Validation");
            return;
        }

        if ($("#tblEmployee tr:last .listEmpCharges").val() == '') {
            toastr.info("Please select UOM.", "Validation");
            return;
        }

        var _url = '/JobTicket/AddEmployee';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { jobTicketDetailId: 0, customerId: cusId, supervisorId: supId, branchId: branchId, isMobileUI: isMobileView },
            success: function (result) {
                console.log("Employee Add Result:", result);
                if (isMobileView) {
                    $('#tblEmployeeMobile').append(result);
                } else {
                    $('#tblEmployee').append(result);
                }
                $(".listEmployee").select2();
                $(".listEmpCharges").select2();
                $(".item-class-dropdown-employee").select2();
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });


    //$("#btnAddContractEmployee").click(function () {
    //    var cusId = $("#CustomerId").val();
    //    var supId = $("#SupervisorId").val();
    //    if (supId == undefined || supId == "") {
    //        toastr.info("Please select Supervisor", "Validation");
    //        return;
    //    }
    //    var _url = '/JobTicket/AddContractEmployee';
    //    $.ajax({
    //        url: _url,
    //        type: 'POST',
    //        data: { SupervisorId: supId, customerId: cusId },
    //        success: function (result) {
    //            $('#tblContractEmployee').append(result);
    //            $(".listConEmployee").select2();
    //            $(".listConEmpCharges").select2();
    //        },
    //        error: function (jqXHR) {
    //        },
    //        complete: function (jqXHR, status) {
    //        }
    //    });
    //});

    //$("#btnAddPerDiemRequest").click(function () {
    //    //var supId = $("#SupervisorId").val();
    //    //if (supId == undefined || supId == "") {
    //    //    toastr.info("Please select Supervisor", "Validation");
    //    //    return;
    //    //}
    //    var _url = '/JobTicket/AddPerDiemRequest';
    //    $.ajax({
    //        url: _url,
    //        type: 'POST',
    //        success: function (result) {
    //            $('#tblPerDiemRequest').append(result);
    //        },
    //        error: function (jqXHR) {
    //        },
    //        complete: function (jqXHR, status) {
    //        }
    //    });
    //});

    ////Employee Change Evenet in Per Diem Request
    //$("body").on("change", ".PerDiemRequestEmployee", function () {
    //    var Currentid = $(this).val();
    //    var currentrow = $(this).closest('.tr-PerdiemRequest');
    //    if (Currentid == undefined || Currentid == "") {
    //        $(currentrow).find(".Date").empty();
    //        $(currentrow).find(".Date").append('<option value="">-- Select --</option>');
    //        $(currentrow).find(".PerDiemName").text('');
    //        $(currentrow).find(".BillableRate").text('');
    //        $(currentrow).find(".PayDiemRate").text('');
    //        $(currentrow).find(".UOM").text('');
    //        return
    //    }
    //    $.ajax({
    //        url: "/JobTicket/GetPerDiemRequestDateList",
    //        type: "GET",
    //        data: { employeeId: Currentid },
    //        dataType: "json",
    //        traditional: true,
    //        success: function (response) {
    //            if (response.Code == 200) {
    //                var s = '<option value="">-- Select --</option>'
    //                for (var i = 0; i < response.Data.length; i++) {
    //                    s += '<option value="' + response.Data[i].Value + '">' + response.Data[i].Text + '</option>';
    //                }
    //                $(currentrow).find(".Date").html(s);
    //            }
    //            else {
    //                $(currentrow).find(".Date").empty();
    //                $(currentrow).find(".Date").append('<option value="">-- Select --</option>');
    //            }
    //        },
    //        error: function () {
    //            $(currentrow).find(".Date").empty();
    //            $(currentrow).find(".Date").append('<option value="">-- Select --</option>');
    //        }
    //    });
    //    $(currentrow).find(".PerDiemName").text('');
    //    $(currentrow).find(".BillableRate").text('');
    //    $(currentrow).find(".PayDiemRate").text('');
    //    $(currentrow).find(".UOM").text('');
    //});

    //$("body").on("change", ".Date", function () {
    //    var Currentid = $(this).val();
    //    var currentrow = $(this).closest('.tr-PerdiemRequest');
    //    var selectdEmp = 0;
    //    var EmpId = $(this).closest('tr').find(".Date").val();
    //    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
    //        selectdEmp = $('#tblPerDiemRequest .HiddenDate').filter(function () { return this.value == EmpId }).length;
    //        if (selectdEmp > 0) {
    //            toastr.info("The record already exists.", "Validation");
    //            $(currentrow).find(".Date").empty();
    //            $(currentrow).find(".Date").append('<option value="">-- Select --</option>');
    //            return;
    //        }
    //    }
    //    $(this).closest('tr').find(".HiddenDate").val(EmpId);

    //    var employeeId = $(currentrow).find(".PerDiemRequestEmployee").val();
    //    if (Currentid == undefined || Currentid == "") {
    //        $(currentrow).find(".PerDiemName").text('');
    //        $(currentrow).find(".BillableRate").text('');
    //        $(currentrow).find(".PayDiemRate").text('');
    //        $(currentrow).find(".UOM").text('');
    //        return
    //    }
    //    $.ajax({
    //        url: "/JobTicket/GetPerDiemRequestData",
    //        type: "GET",
    //        data: { perDiemRequestId: Currentid, employeeId: employeeId },
    //        dataType: "json",
    //        traditional: true,
    //        success: function (response) {
    //            if (response.Code == 200) {
    //                $(currentrow).find(".PerDiemName").text(response.Data.PerDiemName);
    //                $(currentrow).find(".BillableRate").text(response.Data.BillableRate);
    //                $(currentrow).find(".UOM").text(response.Data.UOMName);
    //                $(currentrow).find(".PayDiemRate").text(response.Data.PerDiemRate);

    //                //$(currentrow).find("#PerDiemName").val(response.Data.PerDiemName);
    //                //$(currentrow).find("#BillableRate").val(response.Data.BillableRate);
    //                //$(currentrow).find("#UOM").val(response.Data.UOMName);
    //                //$(currentrow).find("#PayDiemRate").val(response.Data.PerDiemRate);
    //            }
    //            else {
    //                toastr.error(response.Message, "Error");
    //            }
    //        },
    //        error: function () {
    //            toastr.error("Internal Servar Error", "Error");
    //        }
    //    });
    //});

    //var FleetHour;

    //$("#btnAddFleet").click(function () {
    //    var cusId = $("#CustomerId").val();
    //    if (cusId == undefined || cusId == "") {
    //        toastr.info("Please select Customer", "Validation");
    //        return;
    //    }
    //var invalidInputs = new Array();
    //$("#tblEmployee tbody tr").each(function () {
    //    var row = $(this);
    //    var data = {};
    //    var EmpId = row.find(".employeeId").val();
    //    var Hours = row.find(".empHours").val();
    //    if (EmpId != undefined && EmpId != "") {
    //        data.EmployeeId = EmpId;
    //        data.Hours = Hours;
    //        invalidInputs.push(data);
    //    }
    //});
    //$("#tblContractEmployee tbody tr").each(function () {
    //    var row = $(this);
    //    var data = {};
    //    var EmpId = row.find(".employeeId").val();
    //    var Hours = row.find(".empHours").val();
    //    if (EmpId != undefined && EmpId != "") {
    //        data.EmployeeId = EmpId;
    //        data.Hours = Hours;
    //        invalidInputs.push(data);
    //    }
    //});
    ////if (idArr.length <= 0) {
    ////    toastr.info("Please first add employee or contract employee any one.");
    ////    return;
    ////}
    //var _url = '/JobTicket/AddEditFleet';
    //$.ajax({
    //    url: _url,
    //    type: 'POST',
    //    data: { EmployeeIds: invalidInputs, customerId: cusId },
    //    success: function (result) {
    //        if (result.Code == 400) {
    //            toastr.error(result.Message);
    //        }
    //        else {
    //            $('#tblFleet').append(result);
    //            $(".listFleet").select2();
    //        }
    //    },
    //    error: function (jqXHR) {
    //    },
    //    complete: function (jqXHR, status) {
    //    }
    //});
    //});

    // OLD Code 26-5-2023
    //$(document).on("change", ".EquipmentsPOListIds", function (e) {
    //    SetEqupmentPoItemToGrid();
    //});
    //$("#btnAddEquipments").click(function () {
    //    SetEqupmentPoItemToGrid();
    //    //var _url = '/JobTicket/AddEditEquipment';
    //    //$.ajax({
    //    //    url: _url,
    //    //    type: 'POST',
    //    //    data: { purchaseId: POId },
    //    //    success: function (result) {
    //    //        $('#tblEquipments').append(result);
    //    //        $(".listEquipment").select2();
    //    //        $(".listEquipCharges").select2();
    //    //    },
    //    //    error: function (jqXHR) {
    //    //    },
    //    //    complete: function (jqXHR, status) {
    //    //    }
    //    //});
    //});
    // OLD Code 26-5-023
    //$("#btnAddHaul").click(function () {
    //    SetHualPoItemToGrid();
    //    //var _url = '/JobTicket/AddEditHaul';
    //    //$.ajax({
    //    //    url: _url,
    //    //    type: 'POST',
    //    //    data: { purchaseId: POId },
    //    //    success: function (result) {
    //    //        $('#tblHaul').append(result);
    //    //        $(".listHaul").select2();
    //    //        $(".listEquipCharges").select2();
    //    //    },
    //    //    error: function (jqXHR) {
    //    //    },
    //    //    complete: function (jqXHR, status) {
    //    //    }
    //    //});
    //});
    //$(document).on("change", "#HaulPOListIds", function (e) {
    //    SetHualPoItemToGrid();
    //});
    //$("#btnAddServices").click(function () {
    //    SetServicesPoItemToGrid();

    //    //var _url = '/JobTicket/AddEditService';
    //    //$.ajax({
    //    //    url: _url,
    //    //    type: 'POST',
    //    //    data: { purchaseId: POId },
    //    //    success: function (result) {
    //    //        $('#tblServices').append(result);
    //    //        $(".listService").select2();
    //    //        $(".listEquipCharges").select2();
    //    //    },
    //    //    error: function (jqXHR) {
    //    //    },
    //    //    complete: function (jqXHR, status) {
    //    //    }
    //    //});
    //});
    //$(document).on("change", ".ServicesPOListIds", function (e) {
    //    SetServicesPoItemToGrid();
    //});
    //$("#btnAddMaterial").click(function () {
    //    SetMaterialPoItemToGrid();
    //    //var _url = '/JobTicket/AddEditMaterial';
    //    //$.ajax({
    //    //    url: _url,
    //    //    type: 'POST',
    //    //    data: { purchaseId: POId },
    //    //    success: function (result) {
    //    //        $('#tblMaterial').append(result);
    //    //        $(".listMEmployee").select2();
    //    //        $(".listEquipCharges").select2();
    //    //    },
    //    //    error: function (jqXHR) {
    //    //    },
    //    //    complete: function (jqXHR, status) {
    //    //    }
    //    //});
    //});
    //$(document).on("change", "#MaterialPOListIds", function (e) {
    //    SetMaterialPoItemToGrid();
    //});

    //$(document).on("submit", "#formJobTicket", function (e) {
    //    JobTicketValidation();
    //    e.preventDefault();
    //    var form = $(this);
    //    form.ajaxSubmit({
    //        beforeSubmit: function (arr, $form, options) {
    //            if (!form.valid()) {
    //                return false;
    //            }
    //            else {
    //                arr.push({ name: "IsSaveAsDraft", value: issaveAsDraft, type: "bool" });
    //                return true;
    //            }
    //        },
    //        success: function (res) {
    //            if (res.Code == 200) {
    //                window.location.href = "Index?isListlocation=Yes&isApprovedTickets=-1";
    //                toastr.success(res.Message, "Success");
    //            } else {
    //                toastr.error(res.Message, "Error");
    //            }
    //        },
    //        Errors: function () {
    //            toastr.error("Server get error response.", "Error");
    //        }
    //    });
    //    return false;
    //});

    //var issaveAsDraft = false;

    //$(document).on("click", "#IsSaveAsDraft", function () {
    //    issaveAsDraft = true;
    //});

});

function RemoveRow(that, id) {
    var poId = $(that).closest('tr').find('.PoId').val();
    var _url = '/JobTicket/GetPONameById';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { poId: poId },
        success: function (res) {
            if (id != undefined) {
                if ($('#' + id + '').find("option[value='" + poId.toUpperCase() + "']").length <= 0) {
                    $('#' + id + '').append("<option value='" + res.Data.Value + "'>" + res.Data.Text + "</option>");
                    $('#' + id + '').trigger("chosen:updated");
                }
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });

    $(that).closest('tr').remove();
};

$(document).on("click", "#tabJtList", function (e) {
    var hdnStatus = $("#hdnApprovedTicketsId").val() ? parseInt($("#hdnApprovedTicketsId").val()) : -1;
    if (hdnStatus == 1) {
        $("#mainHeaderName").text('Review Tickets');
    }
    else if (hdnStatus == 2) {
        $("#mainHeaderName").text('Approved Field Tickets');
    }
    else if (hdnStatus == 3) {
        $("#mainHeaderName").text('Rejected Field Tickets');
    }
    else if (hdnStatus == -1) {
        $("#mainHeaderName").text($(this).text()); //Field Ticket List
    }
    else {
        $("#mainHeaderName").text($(this).text());
    }
    //$("#mainHeaderName").text($(this).text())
    SetTimeOut("JobTicketGrid");
});

$(document).on("click", "#tabReadyToInvoice", function (e) {
    $("#mainHeaderName").text($(this).text())
    SetTimeOut("ApprovedJobTicketGrid");
});

$(document).on("click", "#tabInvoices", function (e) {
    $("#mainHeaderName").text($(this).text())
    SetTimeOut("InvoiceTrackerGrid");
});

function SetTimeOut(gridName) {
    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 100)
}

var EmployeeRate;
var ContractEmployeeRate;
var EquipmentRate;
var HaulRate;
var ServiceRate;
var MaterialRate;


function GetEmployeePrediem(that) {

    $(that).closest('tr').find(".employeeTitle").val('');
    $(that).closest('tr').find(".listEmpCharges").val('');
    $(that).closest('tr').find(".listEmpCharges").trigger("change");
    $(that).closest('tr').find(".empHours").val(0);
    $(that).closest('tr').find(".employeeRate").val(0.00);
    $(that).closest('tr').find(".ttlItem").val(0);

    var employeeId = $(that).val();
    var jobTicketDate = $("#JobDate").val();
    var customerId = $("#CustomerId").val();
    var projectId = $("#ProjectId").val();
    if (employeeId == undefined || employeeId == '') {
        return;
    }
    if (jobTicketDate == undefined || jobTicketDate == '') {
        return;
    }
    if (customerId == undefined || customerId == '') {
        return;
    }

    var _url = '/JobTicket/GetEmployeePrediem';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { employeeId: employeeId, jobTicketDate: jobTicketDate, customerId: customerId, projectId: projectId },
        success: function (response) {
            if (response.Data.IsEmpPayroll == false) {
                toastr.info("Selected employee payoll setting not found.", "Info");
            }
            if (response.Code == 200 && response.Data != undefined) {
                $(that).closest('tr').find(".TotalHours").val(response.Data.TotalHours)
                $(that).closest('tr').find(".UsedHours").val(response.Data.UsedHours)
                $(that).closest('tr').find(".NoOfHoursDay").val(response.Data.NoOfHoursDay)
                $(that).closest('tr').find(".IsProjectMarkup").val(response.Data.IsProjectMarkup)

                $(that).closest('tr').find(".employeeTitle option[data-isprediem='true']").remove();
                if (response.Data.ListOfEmployeePreDiem.length > 0) {
                    for (var i = 0; i < response.Data.ListOfEmployeePreDiem.length; i++) {
                        $(that).closest('tr').find(".employeeTitle").append("<option data-isprediem='true' value='" + response.Data.ListOfEmployeePreDiem[i].Value + "'>" + response.Data.ListOfEmployeePreDiem[i].Text + "</option>");
                    }
                }
                if (response.Data.ListOfMileageRequest.length > 0) {
                    for (var i = 0; i < response.Data.ListOfMileageRequest.length; i++) {
                        $(that).closest('tr').find(".employeeTitle").append("<option data-isMilageRequest='true' value='" + response.Data.ListOfMileageRequest[i].Value + "'>" + response.Data.ListOfMileageRequest[i].Text + "</option>");
                    }
                }
                if (response.Data.EmployeeTitleId != '00000000-0000-0000-0000-000000000000') {
                    $(that).closest('tr').find(".employeeTitle")
                        .val(response.Data.EmployeeTitleId.toUpperCase())
                    $(that).closest('tr').find(".employeeTitle").trigger("change");
                } else {
                    $(that).closest('tr').find(".employeeTitle").val('');
                }
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}

function GetEmployeeRate(that) {
    /*alert($(that).closest('tr').find(".listEmployee").val());*/
    var selectdEmp = 0;
    var EmpId = $(that).closest('tr').find(".employeeTitle").val();
    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
        selectdEmp = $('#tblEmployee .employeeId').filter(function () { return this.value == EmpId }).length;
        if (selectdEmp > 0) {
            toastr.info("Please select different Employee.", "Validation");
            var empEleId = "#" + $(that).closest('tr').find(".listEmployee")[0].id;
            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
            return;
        }
    }
    var rateId = $(that).closest('tr').find(".listEmpCharges").val();
    var supId = $("#CustomerId").val();
    var Quantity = $(that).closest('tr').find(".qty").val();
    var JobClassTypeId = $("#JobClassTypeId").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var BranchLocationId = $("#BranchLocationId").val();
    var SubCustomerId = $("#SubCustomerId").val();
    var EmpId = $(that).val();
    if (supId == "" || EmpId == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, employeeId: EmpId, rateId: rateId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId },
        url: '/JobTicket/GetEmployeeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find(".employeeId").val($(that).closest('tr').find(".listEmployee").val());
                $(that).closest('tr').find(".employeeTitle").val(res.data.EmployeeTitleId.toUpperCase());
                $(that).closest('tr').find(".employeeRate").val(parseFloat(res.data.Rate).toFixed(2));

                $(that).closest('tr').find(".IsTaxApply").attr('checked', res.data.IsTaxApply);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);

                //Call Function For Get Tax and calculation.
                GetTax(that);
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}

function SetEmployeeRate(that) {
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        /*$(that).closest('tr').find('.listFleetCharges').val(null).select2();*/
        return;
    }
    var selectedText = $(that).closest('tr').find(".listEmpCharges option:selected").text();
    //if (selectedText.toLowerCase().startsWith("daily")) {
    //    //empHours
    //    $(that).closest('tr').find('.empHours').val(1)
    //    CalculationTax(that);
    //    var totalEmpHour = parseFloat($(that).closest('tr').find('.UsedHours').val());
    //    var ActualHours = parseFloat($(that).closest('tr').find('.TotalHours').val());
    //    var usedHours = parseFloat($(that).closest('tr').find('.NoOfHoursDay').val());
    //    var empName = $(that).closest('tr').find(".listEmployee :selected").text();

    //    if ($(that).closest('tr').find('.IsProjectMarkup').val() == 'true') {
    //        if ((totalEmpHour + usedHours) > ActualHours) {
    //            $(that).closest('tr').find(".listEmpCharges").val('');
    //            $(that).closest('tr').find(".listEmpCharges").trigger('change');
    //            $(that).closest('tr').find(".listEmpCharges").focus();
    //            toastr.info(empName + "'s " + ActualHours + " hours kick in. You cannot create an entry with Daily UOM. Please create an entry with Hourly UOM.", "Validation");
    //            return;
    //        }
    //    }
    //}
    if (selectedText.toLowerCase().startsWith('mileage')) {
        var mileageRequestId = $(that).closest('tr').find(".employeeTitle").val();
        if (mileageRequestId == undefined) {
            mileageRequestId = $(that).closest('tr').find(".EmployeeTitleId").val();
        }
        $.ajax({
            url: "/JobTicket/GetMileageRequestData",
            type: "GET",
            data: { mileageRequestId: mileageRequestId },
            dataType: "json",
            traditional: true,
            success: function (response) {
                if (response.Code == 200) {
                    if ($(that).val().toUpperCase() == response.Data.UOMId.toUpperCase())
                        $(that).closest('tr').find(".employeeRate").val(parseFloat(response.Data.BillableRate).toFixed(2));
                    else
                        $(that).closest('tr').find(".employeeRate").val(0.00);

                    $(that).closest('tr').find(".UOMType").val(response.Data.UOMType);
                }
                else {
                    $(that).closest('tr').find(".employeeRate").val(0.00);
                }
                JobClassTaxable(that, JobClassType);
                ItemTotalEmployee(that);
            },
            error: function () {
            }
        });
        return;
    }

    if (selectedText.toLowerCase().startsWith("hourly") || selectedText.toLowerCase().startsWith("daily")) {

        $('.startTime').datetimepicker({
            useCurrent: true,
            format: "hh:mm A",
            //defaultDate: new Date()
        }).on('dp.change', function () {
            StartTimePic(this);
        });

        $('.endTime').datetimepicker({
            useCurrent: true,
            format: "hh:mm A",
        }).on('dp.change', function () {
            EndTimePic(this);
        });

        $(that).closest('tr').find('.startTime').css("display", "block")
        $(that).closest('tr').find('.endTime').css("display", "block")

    }
    else {
        $(that).closest('tr').find('.startTime').css("display", "none");
        $(that).closest('tr').find('.endTime').css("display", "none");
    }
    if ($(that).closest('tr').find('.IsPrediem').val() == 'true' || $(that).closest('tr').find('.IsPrediem').val() == 'True') {
        var perDiemRequestId = $(that).closest('tr').find(".employeeTitle").val();
        if (perDiemRequestId == undefined) {
            perDiemRequestId = $(that).closest('tr').find(".EmployeeTitleId").val();
        }
        var employeeId = $(that).closest('tr').find(".listEmployee ").val();
        if (employeeId == undefined) {
            employeeId = $(that).closest('tr').find(".employeeId").val();
        }

        $.ajax({
            url: "/JobTicket/GetPerDiemRequestData",
            type: "GET",
            data: { perDiemRequestId: perDiemRequestId, employeeId: employeeId },
            dataType: "json",
            traditional: true,
            success: function (response) {
                if (response.Code == 200) {
                    if ($(that).val().toUpperCase() == response.Data.UOMId.toUpperCase())
                        $(that).closest('tr').find(".employeeRate").val(parseFloat(response.Data.PerDiemRate).toFixed(2));
                    else
                        $(that).closest('tr').find(".employeeRate").val(0.00);

                    $(that).closest('tr').find(".UOMType").val(response.Data.UOMType);
                }
                else {
                    $(that).closest('tr').find(".employeeRate").val(0.00);
                }
                JobClassTaxable(that, JobClassType);
                ItemTotalEmployee(that);
            },
            error: function () {
            }
        });
        return;
    }

    var EmpId = $(that).closest('tr').find(".employeeTitle").val();
    if (EmpId == undefined) {
        EmpId = $(that).closest('tr').find(".EmployeeTitleId").val();
    }
    var rateId = $(that).closest('tr').find(".listEmpCharges").val();
    var supId = $("#CustomerId").val();
    var Quantity = $(that).closest('tr').find(".empHours").val();
    var IsProjectMarkup = $(that).closest('tr').find(".IsProjectMarkup").val();
    var JobClassTypeId = $("#JobClassTypeId").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var BranchLocationId = $("#BranchLocationId").val();
    var employeeId = $(that).closest('tr').find(".listEmployee ").val();
    var SubCustomerId = $("#SubCustomerId").val();
    if (employeeId == undefined) {
        employeeId = $(that).closest('tr').find(".employeeId").val();
    }
    //var EmpId = $(that).val();
    if (supId == "" || EmpId == "") {
        $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".employeeRate").val(0.00);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, subCustomerId: SubCustomerId, employeeId: EmpId, rateId: rateId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, UserId: employeeId, IsProjectMarkup: IsProjectMarkup },
        url: '/JobTicket/GetEmployeeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find(".employeeRate").val(parseFloat(res.data.Rate).toFixed(2));

                $(that).closest('tr').find(".IsTaxApply").prop('checked', res.data.IsTaxApply);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
                //Call Function For Get Tax and calculation.
                // GetTax(that);
            }
            else {
                $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
                $(that).closest('tr').find(".employeeRate").val(0.00);
                $(that).closest('tr').find(".txtTaxAmount").val(0);
                /*toastr.info(res.Message, "Validation")*/
            }
            JobClassTaxable(that, JobClassType);
            ItemTotalEmployee(that);
        },
        error: function (e) {
            $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
            $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
            $(that).closest('tr').find(".txtTaxAmount").val(0);
            $(that).closest('tr').find(".employeeRate").val(0.00);
        }
    });
    //var rateTypeId = $(that).val();
    //if (EmployeeRate != null) {
    //    switch (rateTypeId) {
    //        case "1":
    //            $(that).closest('tr').find('.employeeRate').val(EmployeeRate.data.Rate);
    //            break;
    //        case "2":
    //            $(that).closest('tr').find('.employeeRate').val(EmployeeRate.data.OvertimeRate);
    //            break;
    //        case "3":
    //            $(that).closest('tr').find('.employeeRate').val(0);
    //            break;
    //        default:
    //            $(that).closest('tr').find('.employeeRate').val(0);
    //    }
    //}
}



function GetEmployeesByTitleId(employeeTitleId, row, supervisorId, branchId) {
    setTimeout(function () {

        if (!employeeTitleId) {
            alert("Please select Employee Title");
            return;
        }

        if (!supervisorId || supervisorId === "00000000-0000-0000-0000-000000000000") {
            alert("Please select Supervisor");
            return;
        }

        if (!branchId || branchId === "0") {
            alert("Please select Branch Location");
            return;
        }

        $.ajax({
            url: "/JobTicket/GetEmployeesByTitleId",
            type: 'GET',
            data: {
                employeeTitleId: employeeTitleId,
                supervisorId: supervisorId,
                branchId: branchId
            },
            success: function (data) {
                var dropdown = row.find('.listEmployee');
                dropdown.empty().append('<option value="">-- Select --</option>');
                $.each(data, function (index, employee) {
                    dropdown.append('<option value="' + employee.Value + '">' + employee.Text + '</option>');
                });
            },
            error: function (xhr, status, error) {
                console.error("Error fetching employees:", error);
                alert("Could not load employee list.");
            }
        });
    }, 200); // Let the DOM settle
}

if ($("#AFENumber").length) {
    $("#AFENumber").autocomplete({
        source: function (request, response) {
            var branchId = $("#BranchLocationId").val();
            var customer = $("#CustomerId").val();
            var subcustomer = $("#SubCustomerId").val();
            //var leaseId = $("#LeaseLocationId").val();
            var jobTypeId = $("#JobClassTypeId").val();
            var billingTypeId = $("#BillingTypeId").val();
            var _url = "/JobTicket/GetAFEs?afeName=" + encodeURIComponent(request.term) + "&customerId=" + customer + "&subcustomerId=" + subcustomer + "&branchLocationId=" + branchId + "&jobClassTypeId=" + jobTypeId + "&billingTypeId=" + billingTypeId;
            $.ajax({
                url: _url,
                global: false,
                success: function (data) {
                    if (data && data.length > 0) {
                        let counter = 1;
                        response($.map(data, function (item) {
                            return {
                                label: counter++ + ". " + item.AFENumber,
                                value: item.AFENumber,
                                LeaseLocationId: item.LeaseLocationId,
                                LeaseLocationName: item.LeaseLocationName
                            };
                        }));
                    }
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    var err = eval("(" + XMLHttpRequest.responseText + ")");
                    alert(err.Message)
                },
                complete: function (jqXHR, status) {
                }
            });
        },
        select: function (event, ui) {
            $("#LeaseLocationId").val(ui.item.LeaseLocationId.toUpperCase()).trigger('change.select2');
        }
        //minLength: 3
    }).autocomplete("instance")._renderItem = function (ul, item) {
        return $("<li>")
            .append("<div><strong>" + item.label + "</strong><br><em style='color: gray;'>"
                + item.LeaseLocationName + "</em></div>")
            .appendTo(ul);
    };
}

function GetPrediemData(element) {
    var employeeTitleId = $(element).val();
    var that = $(element).closest('tr');

    var empId = $(that).closest('tr').find(".listEmployee").val();
    if (employeeTitleId && (empId == '' || empId == undefined)) {
        var supervisorId = $('#SupervisorId').val();
        var branchId = $('#BranchLocationId').val();
        console.log('supid', supervisorId);
        console.log('branchid', branchId);
        if (supervisorId && branchId) {
            GetEmployeesByTitleId(employeeTitleId, that, supervisorId, branchId);
        }
    }
    $(that).closest('tr').find(".empHours").val(0);
    $(that).closest('tr').find(".employeeRate").val(0.00);
    $(that).closest('tr').find(".ttlItem").val(0);
    if ($(that).closest('tr').find(".employeeTitle").val() == '') {
        $(that).closest('tr').find(".listEmpCharges").val('');
        $(that).closest('tr').find(".listEmpCharges").trigger("change");
        return;
    }
    if ($(that).closest('tr').find('.employeeTitle option:selected').attr("data-isprediem") == 'true' || $(that).closest('tr').find('.employeeTitle option:selected').attr("data-isprediem") == 'True') {
        $(that).closest('tr').find(".listEmpCharges").val('');
        $(that).closest('tr').find(".listEmpCharges").removeProp('disabled');
        $(that).closest('tr').find(".listEmpCharges").trigger("change");
        $(that).closest('tr').find('.empHours').val(1);
        $(that).closest('tr').find('.IsPrediem').val(true);
        $(that).closest('tr').find('.empHours').css({ "pointer-events": "none" });
        $(that).closest('tr').find('.empHours').attr("readonly", "readonly")

        var employeeId = $(that).closest('tr').find('.listEmployee').val();
        if (employeeId == undefined || employeeId == '') {
            return;
        }
        var perDiemRequestId = $(that).val();
        if (perDiemRequestId == undefined || perDiemRequestId == '') {
            return;
        }

        $.ajax({
            url: "/JobTicket/GetPerDiemRequestData",
            type: "GET",
            data: { perDiemRequestId: perDiemRequestId, employeeId: employeeId },
            dataType: "json",
            traditional: true,
            success: function (response) {
                if (response.Code == 200) {
                    $(that).closest('tr').find('.listEmpCharges').empty();
                    $(that).closest('tr').find('.listEmpCharges').append("<option value>-- Select --</option>");
                    $(that).closest('tr').find('.listEmpCharges').append("<option value='" + response.Data.UOMId + "'>" + response.Data.UOMName + "</option>");
                    $(that).closest('tr').find(".listEmpCharges").val(response.Data.UOMId);
                    $(that).closest('tr').find(".listEmpCharges").trigger("change");
                    $(that).closest('tr').find(".employeeRate").val(parseFloat(response.Data.PerDiemRate).toFixed(0));
                    $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
                    var Hours = $(that).closest('tr').find(".empHours").val();
                    var Rate = response.Data.PerDiemRate;
                    var taxApply = 0;
                    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

                    if (ApplicableTax > 0)
                        taxApply = (totalAmount * ApplicableTax) / 100;
                    else
                        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
                    $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
                    $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(2));
                }
                else {
                }
            },
            error: function () {
            }
        });
    }
    else if ($(that).closest('tr').find('.employeeTitle option:selected').attr("data-ismilagerequest") == 'true' || $(that).closest('tr').find('.employeeTitle option:selected').attr("data-ismilagerequest") == 'True') {
        var mileageRequestId = $(that).val();
        $(that).closest('tr').find(".MileageRequestId").val(mileageRequestId);
        $(that).closest('tr').find(".listEmpCharges").val('');
        $(that).closest('tr').find(".listEmpCharges").removeProp('disabled');
        $(that).closest('tr').find(".listEmpCharges").trigger("change");
        $(that).closest('tr').find('.empHours').val(1);
        $(that).closest('tr').find('.empHours').css({ "pointer-events": "unset" });
        $(that).closest('tr').find('.empHours').removeAttr("readonly")

        if (mileageRequestId == undefined || mileageRequestId == '') {
            return;
        }

        $.ajax({
            url: "/JobTicket/GetMileageRequestData",
            type: "GET",
            data: { mileageRequestId: mileageRequestId },
            dataType: "json",
            success: function (response) {
                if (response.Code == 200) {
                    $(that).closest('tr').find('.listEmpCharges').empty();
                    $(that).closest('tr').find('.listEmpCharges').append("<option value>-- Select --</option>");
                    $(that).closest('tr').find('.listEmpCharges').append("<option value='" + response.Data.UOMId + "'>" + response.Data.UOMName + "</option>");
                    $(that).closest('tr').find(".listEmpCharges").val(response.Data.UOMId);
                    $(that).closest('tr').find(".listEmpCharges").trigger("change");
                    $(that).closest('tr').find(".employeeRate").val(parseFloat(response.Data.BillableRate).toFixed(2));
                    $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
                    var Hours = $(that).closest('tr').find(".empHours").val();
                    var Rate = response.Data.BillableRate;
                    var taxApply = 0;
                    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

                    if (ApplicableTax > 0)
                        taxApply = (totalAmount * ApplicableTax) / 100;
                    else
                        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
                    $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
                    $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(2));
                }
                else {
                }
            },
            error: function () {
            }
        });
    }
    else {
        $(that).closest('tr').find(".listEmpCharges").removeProp('disabled');
        $(that).closest('tr').find(".listEmpCharges").trigger("change");
        $(that).closest('tr').find('.IsPrediem').val(false);
        $(that).closest('tr').find('.empHours').css({ "pointer-events": "unset" });
        $(that).closest('tr').find('.empHours').removeAttr("readonly")

        var ProjectId = $("#ProjectId").val();
        var cusId = $("#CustomerId").val();
        var employeeTitleId = $(that).closest('tr').find(".employeeTitle").val();
        var subCusId = $("#SubCustomerId").val();
        if (subCusId != undefined && subCusId > 0)
            cusId = subCusId;

        var _url = '/JobTicket/GetEmployeeUOM';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { employeeTitleId: employeeTitleId, projectId: ProjectId, custId: cusId },
            success: function (result) {
                if (result.Code == 200) {
                    $(that).closest('tr').find('.IsProjectMarkup').val(result.Data.IsProjectMarkup)

                    $(that).closest('tr').find('.listEmpCharges').empty();
                    $(that).closest('tr').find('.listEmpCharges').append("<option value>-- Select --</option>");

                    if (result.Data.ListOfEmployeeChargesType.length > 0) {
                        for (var i = 0; i < result.Data.ListOfEmployeeChargesType.length; i++) {
                            $(that).closest('tr').find('.listEmpCharges').append("<option value='" + result.Data.ListOfEmployeeChargesType[i].Value + "'>" + result.Data.ListOfEmployeeChargesType[i].Text + "</option>");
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
}

//Global ariable fot ApplicableTax
var ApplicableTax = 0;

function GetTax(that) {
    var EmpId = $(that).closest('tr').find(".listEmployee").val();
    var rateId = $(that).closest('tr').find(".listEmpCharges").val();
    var supId = $("#CustomerId").val();
    var jobClassTypeId = $("#JobClassTypeId").val();
    var leaseLocationId = $("#LeaseLocationId").val();
    var branchLocationId = $("#BranchLocationId").val();

    //var EmpId = $(that).val();
    if ((supId == "" || supId == undefined) || (EmpId == "" || EmpId == undefined) || (jobClassTypeId == "" || jobClassTypeId == undefined) || (leaseLocationId == "" || supId == leaseLocationId) || (branchLocationId == "" || branchLocationId == undefined) || (rateId == "" || rateId == undefined)) {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, jobClassTypeId: jobClassTypeId, leaseLocationId: leaseLocationId, branchLocationId: branchLocationId, employeeId: EmpId, UOMForCustomerAndVendorId: rateId },
        url: '/JobTicket/GetTaxPercentage',
        success: function (res) {
            if (res != null && res != undefined && res.data != undefined && res.Code == 200) {
                ApplicableTax = res.data.TaxPercentage;
                $("#TaxPercentage").val(ApplicableTax);
                $("#lblTaxPercentage").val(ApplicableTax);
                if (res.data.IsTaxApply) {
                    $(that).closest('tr').find(".IsTaxApply").prop('checked', true);
                }
                else {
                    $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
                }
                CalculationTax(that);
            }
            else {
                /*toastr.info(res.Message, "Validation")*/
            }
        },
        error: function (e) {
        }
    });
}

function CalculationTax(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest('tr').find('.UOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.empHours').val());
        $(that).closest('tr').find('.empHours').val(fqty);
    }
    var Hours = $(that).closest('tr').find(".empHours").val();
    var Rate = $(that).closest('tr').find(".employeeRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

    $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxable(that, JobClassType);

    ItemTotalEmployee(that);
}

//function GetContractEmployeeRate(that) {
//    var selectdEmp = 0;
//    var EmpId = $(that).closest('tr').find(".employeeTitle").val();
//    var Quantity = $(that).closest('tr').find(".qty").val();
//    var JobClassTypeId = $("#JobClassTypeId").val();
//    var LeaseLocationId = $("#LeaseLocationId").val();
//    var BranchLocationId = $("#BranchLocationId").val();
//    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
//        selectdEmp = $('#tblContractEmployee .employeeId').filter(function () { return this.value == EmpId }).length;
//        if (selectdEmp > 0) {
//            toastr.info("Please select different Employee.", "Validation");
//            var empEleId = "#" + $(that).closest('tr').find(".listConEmployee")[0].id;
//            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
//            return;
//        }
//    }
//    var rateId = $(that).closest('tr').find(".listConEmpCharges").val();
//    var supId = $("#CustomerId").val();
//    var EmpId = $(that).val();
//    if (supId == "" || EmpId == "") {
//        $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.00);
//        $(that).closest('tr').find(".txtTaxAmount").val(0.00);
//        $(that).closest('tr').find(".employeeRate").val(0.00);
//        return;
//    }

//    var supId = $("#CustomerId").val();
//    var EmpId = $(that).val();
//    if (supId == "" || EmpId == "") {
//        return;
//    }
//    $.ajax({
//        type: "GET",
//        traditional: true,
//        async: true,
//        data: { customerId: supId, employeeId: EmpId, rateId: rateId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId },
//        url: '/JobTicket/GetEmployeeRates',
//        success: function (res) {
//            if (res != null && res != undefined && res.Code == 200) {
//                $(that).closest('tr').find(".employeeTitle").val(res.data.EmployeeTitleId.toUpperCase());
//                $(that).closest('tr').find(".employeeRate").val(parseFloat(res.data.Rate).toFixed(2));
//                $(that).closest('tr').find(".employeeId").val($(".listConEmployee").val());

//                $(that).closest('tr').find(".IsTaxApply").prop('checked', res.data.IsTaxApply);
//                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
//                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
//                //GetTaxContractEmp(that);
//            }
//            else {
//                $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.00);
//                $(that).closest('tr').find(".employeeRate").val(0.00);
//                $(that).closest('tr').find(".txtTaxAmount").val(0.00);
//                toastr.info(res.Message, "Validation")
//            }
//        },
//        error: function (e) {
//            $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//            $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.00);
//            $(that).closest('tr').find(".txtTaxAmount").val(0.00);
//            $(that).closest('tr').find(".employeeRate").val(0.00);
//        }
//    });
//}

//function SetContractEmployeeRate(that) {
//    var rateId = $(that).closest('tr').find(".listConEmpCharges").val();
//    var supId = $("#CustomerId").val();
//    var EmpId = $(that).closest('tr').find(".listConEmployee").val();
//    var Quantity = $(that).closest('tr').find(".qty").val();
//    var JobClassTypeId = $("#JobClassTypeId").val();
//    var LeaseLocationId = $("#LeaseLocationId").val();
//    var BranchLocationId = $("#BranchLocationId").val();
//    if (supId == "" || EmpId == "") {
//        $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.00);
//        $(that).closest('tr').find(".txtTaxAmount").val(0.00);
//        $(that).closest('tr').find(".employeeRate").val(0.00);
//        return;
//    }

//    $.ajax({
//        type: "GET",
//        traditional: true,
//        async: true,
//        data: { customerId: supId, employeeId: EmpId, rateId: rateId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId },
//        url: '/JobTicket/GetEmployeeRates',
//        success: function (res) {
//            if (res != null && res != undefined && res.Code == 200) {
//                $(that).closest('tr').find(".employeeTitle").val(res.data.EmployeeTitleId.toUpperCase());
//                $(that).closest('tr').find(".employeeRate").val(parseFloat(res.data.Rate).toFixed(2));
//                $(that).closest('tr').find(".employeeId").val($(".listConEmployee").val());

//                $(that).closest('tr').find(".IsTaxApply").prop('checked', res.data.IsTaxApply);
//                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
//                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);

//                //GetTaxContractEmp(that);
//            }
//            else {
//                $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
//                $(that).closest('tr').find(".txtTaxAmount").val(0);
//                $(that).closest('tr').find(".employeeRate").val(0.00);

//                toastr.info(res.Message, "Validation")
//            }
//        },
//        error: function (e) {
//            $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//            $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
//            $(that).closest('tr').find(".txtTaxAmount").val(0);
//            $(that).closest('tr').find(".employeeRate").val(0.00);
//        }
//    });
//}

//function GetTaxContractEmp(that) {
//    var EmpId = $(that).closest('tr').find(".listConEmployee").val();
//    var rateId = $(that).closest('tr').find(".listConEmpCharges").val();
//    var supId = $("#CustomerId").val();
//    var jobClassTypeId = $("#JobClassTypeId").val();
//    var leaseLocationId = $("#LeaseLocationId").val();
//    var branchLocationId = $("#BranchLocationId").val();

//    if ((supId == "" || supId == undefined) || (EmpId == "" || EmpId == undefined) || (jobClassTypeId == "" || jobClassTypeId == undefined) || (leaseLocationId == "" || supId == leaseLocationId) || (branchLocationId == "" || branchLocationId == undefined) || (rateId == "" || rateId == undefined)) {
//        return;
//    }
//    $.ajax({
//        type: "GET",
//        traditional: true,
//        async: true,
//        data: { customerId: supId, jobClassTypeId: jobClassTypeId, leaseLocationId: leaseLocationId, branchLocationId: branchLocationId, employeeId: EmpId, UOMForCustomerAndVendorId: rateId },
//        url: '/JobTicket/GetTaxPercentage',
//        success: function (res) {
//            if (res != null && res != undefined && res.data != undefined && res.Code == 200) {
//                ApplicableTax = res.data.TaxPercentage;
//                $("#TaxPercentage").val(ApplicableTax);
//                if (res.data.IsTaxApply) {
//                    $(that).closest('tr').find(".IsTaxApply").prop('checked', true);
//                }
//                else {
//                    $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
//                }
//                CalculationTax(that);
//            }
//            else {
//                /*toastr.info(res.Message, "Validation")*/
//            }
//        },
//        error: function (e) {
//        }
//    });
//}

function GetEquipmentRate(that) {
    var selectdEmp = 0;
    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
        selectdEmp = $('#tblEquipments .itemId').filter(function () { return this.value == EmpId }).length;
        if (selectdEmp > 0) {
            toastr.info("Please select different Equipment.", "Validation");
            var empEleId = "#" + $(that).closest('tr').find(".listEquipment")[0].id;
            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
            return;
        }
    }
    var supId = $("#CustomerId").val();
    var itemId = $(that).val();
    if (supId == "" || itemId == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, itemCodeId: itemId },
        url: '/JobTicket/GetEquipmentItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                EquipmentRate = res;
                $(that).closest('tr').find(".itemId").val($(that).closest('tr').find(".listEquipment").val());
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}
function TriggerUOMRateCalculationOnLoad() {
    $('#tblEquipments tbody tr').each(function () {
        const $row = $(this);
        const selectedUOM = $row.find('.listEquipCharges').val();
        const isUOMSelected = selectedUOM !== "" && selectedUOM !== null && selectedUOM !== undefined;

        if (isUOMSelected) {
            // Manually trigger onchange
            $row.find('.listEquipCharges').trigger('change');
        }
    });
}

function GetHaulRate(that) {
    var selectdEmp = 0;
    var EmpId = $(that).closest('tr').find(".listHaul").val();
    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
        selectdEmp = $('#tblHaul .itemId').filter(function () { return this.value == EmpId }).length;
        if (selectdEmp > 0) {
            toastr.info("Please select different Haul.", "Validation");
            var empEleId = "#" + $(that).closest('tr').find(".listHaul")[0].id;
            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
            return;
        }
    }
    var supId = $("#CustomerId").val();
    var itemId = $(that).val();
    if (supId == "" || itemId == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: false,
        data: { customerId: supId, itemCodeId: itemId },
        url: '/JobTicket/GetHaulItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                HaulRate = res;
                /* $(that).closest('tr').find(".haulId").val($(that).closest('tr').find(".listHaul").val());*/
                $(that).closest('tr').find(".itemId").val(res.data.ItemCodeId);
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}

function GetServiceRate(that) {
    var selectdEmp = 0;
    var EmpId = $(that).closest('tr').find(".listService").val();
    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
        selectdEmp = $('#tblServices .itemId').filter(function () { return this.value == EmpId }).length;
        if (selectdEmp > 0) {
            toastr.info("Please select different Service.", "Validation");
            var empEleId = "#" + $(that).closest('tr').find(".listService")[0].id;
            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
            return;
        }
    }
    var supId = $("#CustomerId").val();
    var itemId = $(that).val();
    if (supId == "" || itemId == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, itemCodeId: itemId },
        url: '/JobTicket/GetServiceItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                ServiceRate = res;
                $(that).closest('tr').find(".itemId").val($(that).closest('tr').find(".listService").val());
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}

function GetMaterialRate(that) {
    var selectdEmp = 0;
    var EmpId = $(that).closest('tr').find(".listMEmployee").val();
    if (EmpId != undefined && EmpId != "00000000-0000-0000-0000-000000000000") {
        selectdEmp = $('#tblMaterial .itemId').filter(function () { return this.value == EmpId }).length;
        if (selectdEmp > 0) {
            toastr.info("Please select different Material.", "Validation");
            var empEleId = "#" + $(that).closest('tr').find(".listMEmployee")[0].id;
            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
            return;
        }
    }
    var supId = $("#CustomerId").val();
    var itemId = $(that).val();
    if (supId == "" || itemId == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, itemCodeId: itemId },
        url: '/JobTicket/GetMaterialItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                MaterialRate = res;
                $(that).closest('tr').find(".itemId").val($(that).closest('tr').find(".listMEmployee").val());
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}

/////////  Remove later. ///////////
function GetSetFleetRate(that) {
    var supId = $("#CustomerId").val();
    var fleatID = $(that).closest('tr').find(".listFleet").val();
    var rateTypeId = $(that).closest('tr').find(".listFleetCharges").val();
    var selectdEmp = 0;
    if (fleatID != "" && fleatID != undefined && fleatID != "00000000-0000-0000-0000-000000000000") {
        selectdEmp = $('#tblFleet .itemId').filter(function () { return this.value == fleatID }).length;
        if (selectdEmp > 0) {
            toastr.info("Please select different Fleet.", "Validation");
            var empEleId = "#" + $(that).closest('tr').find(".listFleet")[0].id;
            $("#" + $(that).closest('tr').find(empEleId)).select2('open');
            return;
        }
    }
    if (supId == "" || fleatID == "") {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, fleetId: fleatID, rateId: rateTypeId },
        url: '/JobTicket/GetFleetRate',
        success: function (res) {
            $(that).closest('tr').find(".listFleet").val($(that).closest('tr').find(".listFleet").val());
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find(".fleetRate").val(res.data.Rate);

                GetTaxFleet(that);
                //$("#tblEmployee tbody tr").each(function () {
                //    var row = $(this);
                //    var EmpHours = row.find(".empHours").val();
                //    var EmpoId = row.find(".employeeId").val();
                //    if (EmpoId.toLowerCase() == res.data.EmployeeId.toLowerCase()) {
                //        $(that).closest('tr').find(".fleetHours").val(EmpHours)
                //    }
                //});
                //$("#tblContractEmployee tbody tr").each(function () {
                //    var row = $(this);
                //    var EmpHours = row.find(".empHours").val();
                //    var EmpoId = row.find(".employeeId").val();
                //    if (EmpoId.toLowerCase() == res.data.EmployeeId.toLowerCase()) {
                //        $(that).closest('tr').find(".fleetHours").val(EmpHours)
                //    }
                //});
            }
            else {
                toastr.info(res.Message, "Validation")
            }
        },
        error: function (e) {
        }
    });
}

function GetTaxFleet(that) {
    var assignAssetId = $(that).closest('tr').find(".listFleet").val();
    var rateId = $(that).closest('tr').find(".listFleetCharges").val();
    var supId = $("#CustomerId").val();
    var jobClassTypeId = $("#JobClassTypeId").val();
    var leaseLocationId = $("#LeaseLocationId").val();
    var branchLocationId = $("#BranchLocationId").val();

    if ((supId == "" || supId == undefined) || (assignAssetId == "" || assignAssetId == undefined) || (jobClassTypeId == "" || jobClassTypeId == undefined) || (leaseLocationId == "" || supId == leaseLocationId) || (branchLocationId == "" || branchLocationId == undefined) || (rateId == "" || rateId == undefined)) {
        return;
    }
    $.ajax({
        type: "GET",
        traditional: true,
        async: true,
        data: { customerId: supId, jobClassTypeId: jobClassTypeId, leaseLocationId: leaseLocationId, branchLocationId: branchLocationId, assignAssetId: assignAssetId, UOMForCustomerAndVendorId: rateId },
        url: '/JobTicket/GetTaxPercentageForAsset',
        success: function (res) {
            if (res != null && res != undefined && res.data != undefined && res.Code == 200) {
                ApplicableTax = res.data.TaxPercentage;
                $("#TaxPercentage").val(ApplicableTax);
                $("#lblTaxPercentage").val(ApplicableTax);
                if (res.data.IsTaxApply) {
                    $(that).closest('tr').find(".IsTaxApply").prop('checked', true);
                }
                else {
                    $(that).closest('tr').find(".IsTaxApply").prop('checked', false);
                }
                CalculationTaxForFleet(that);
            }
            else {
                /*toastr.info(res.Message, "Validation")*/
            }
        },
        error: function (e) {
        }
    });
}

function EditEmpoloyee(that) {

    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var cusId = $("#CustomerId").val();
    var supId = $("#SupervisorId").val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { SupervisorId: supId, jobTicketDetailId: JobTicketDetailId, customerId: cusId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblEmployee >tbody >tr').length == 0)
                $('#tblEmployee').append(result);
            else if (index == 0)
                $('#tblEmployee > tbody > tr').eq(index).before(result);
            else
                $('#tblEmployee > tbody > tr').eq(index - 1).after(result);
            $(".listEmployee").select2();
            $(".listEmpCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};
function EditPerDiemList(that) {
    var Id = $(that).closest('tr').find('.Id').val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddPerDiemRequest';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblPerDiemRequest >tbody >tr').length == 0)
                $('#tblPerDiemRequest').append(result);
            else if (index == 0)
                $('#tblPerDiemRequest > tbody > tr').eq(index).before(result);
            else
                $('#tblPerDiemRequest > tbody > tr').eq(index - 1).after(result);

        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};
function EditContractEmpoloyee(that) {
    var cusId = $("#CustomerId").val();
    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var supId = $("#SupervisorId").val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddContractEmployee';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { SupervisorId: supId, jobTicketDetailId: JobTicketDetailId, customerId: cusId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblContractEmployee >tbody >tr').length == 0)
                $('#tblContractEmployee').append(result);
            else if (index == 0)
                $('#tblContractEmployee > tbody > tr').eq(index).before(result);
            else
                $('#tblContractEmployee > tbody > tr').eq(index - 1).after(result);
            $(".listConEmployee").select2();
            $(".listConEmpCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

function EditFleet(that) {
    var cusId = $("#CustomerId").val();
    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddEditFleet';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobTicketDetailId: JobTicketDetailId, customerId: cusId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblFleet >tbody >tr').length == 0)
                $('#tblFleet').append(result);
            else if (index == 0)
                $('#tblFleet > tbody > tr').eq(index).before(result);
            else
                $('#tblFleet > tbody > tr').eq(index - 1).after(result);
            $(".listFleet").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

function EditEquipment(that) {
    var POId = $("#PurchaseOrderId").val();
    if (POId == "" || POId == "selected" || POId == undefined) {
        toastr.info("Please Select Purchase Order.", "Validation")
        return;
    }
    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddEditEquipment';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobTicketDetailId: JobTicketDetailId, purchaseId: POId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblEquipments >tbody >tr').length == 0)
                $('#tblEquipments').append(result);
            else if (index == 0)
                $('#tblEquipments > tbody > tr').eq(index).before(result);
            else
                $('#tblEquipments > tbody > tr').eq(index - 1).after(result);
            $(".listEquipment").select2();
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

function EditHaul(that) {
    var POId = $("#PurchaseOrderId").val();
    if (POId == "" || POId == "selected" || POId == undefined) {
        toastr.info("Please Select Purchase Order.", "Validation")
        return;
    }
    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddEditHaul';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobTicketDetailId: JobTicketDetailId, purchaseId: POId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblHaul >tbody >tr').length == 0)
                $('#tblHaul').append(result);
            else if (index == 0)
                $('#tblHaul > tbody > tr').eq(index).before(result);
            else
                $('#tblHaul > tbody > tr').eq(index - 1).after(result);
            $(".listHaul").select2();
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

function EditService(that) {
    var POId = $("#PurchaseOrderId").val();
    if (POId == "" || POId == "selected" || POId == undefined) {
        toastr.info("Please Select Purchase Order.", "Validation")
        return;
    }
    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddEditService';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobTicketDetailId: JobTicketDetailId, purchaseId: POId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblServices >tbody >tr').length == 0)
                $('#tblServices').append(result);
            else if (index == 0)
                $('#tblServices > tbody > tr').eq(index).before(result);
            else
                $('#tblServices > tbody > tr').eq(index - 1).after(result);

            $(".listService").select2();
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditMaterial(that) {
    var POId = $("#PurchaseOrderId").val();
    if (POId == "" || POId == "selected" || POId == undefined) {
        toastr.info("Please Select Purchase Order.", "Validation")
        return;
    }
    var JobTicketDetailId = $(that).closest('tr').find('.jobticketDetailId').val();
    var index = $(that).closest('tr').index();
    var _url = '/JobTicket/AddEditMaterial';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobTicketDetailId: JobTicketDetailId, purchaseId: POId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblMaterial >tbody >tr').length == 0)
                $('#tblMaterial').append(result);
            else if (index == 0)
                $('#tblMaterial > tbody > tr').eq(index).before(result);
            else
                $('#tblMaterial > tbody > tr').eq(index - 1).after(result);
            $(".listMEmployee").select2();
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function GetAfeNumber() {
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }

    // Get all parameters for cache key generation and API call
    var branchId = $("#BranchLocationId").val();
    var subCusId = $("#SubCustomerId").val();
    var leaseId = $("#LeaseLocationId").val();
    var jobTypeId = $("#JobClassTypeId").val();
    var billingTypeId = $("#BillingTypeId").val();
    var currentAFENumber = $("#AFENumber").val();

    // Cache Implementation - Phase 2: AFE Lookup with corrected key structure
    // Key must include ALL parameters that affect AFE results: Customer + SubCustomer + LeaseLocation + JobType + BillingType
    const cacheKey = `afe_${cusId}_${subCusId || 'DIRECT'}_${leaseId || 'NONE'}_${jobTypeId || 'NONE'}_${billingTypeId || 'NONE'}`;
    const cachedData = jobTicketCache.get(cacheKey);

    if (cachedData) {
        console.log(`Cache HIT for AFE lookup: ${cacheKey}`);
        populateAFEData(cachedData);
        return;
    }

    console.log(`Cache MISS for AFE lookup: ${cacheKey} - Fetching from API`);

    var _url = '/JobTicket/GetAfeNumber';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: {
            branchId: branchId, custId: cusId, leaseLocId: leaseId, subcustomer: subCusId,
            jobClassTypeId: jobTypeId, billingTypeId: billingTypeId, currentAFENumber: currentAFENumber
        },
        success: function (res) {
            if (res.Code == 200 && res.Data) {
                // Cache the AFE data for 15 minutes (project data can change)
                const cacheTTL = 15 * 60 * 1000; // 15 minutes
                jobTicketCache.set(cacheKey, res.Data, cacheTTL);

                console.log(`Cached AFE data for: ${cacheKey}`);

                populateAFEData(res.Data);
            } else {
                //toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {
            console.error(`GetAfeNumber API error for key: ${cacheKey}`);
            /*toastr.error("Error while inserting data");*/
            // Don't cache errors - let it retry on next request
        },
        complete: function () {
            // Clean up duplicate lease locations
            const seenOptionValues = new Set();
            $("#LeaseLocationId option").each(function () {
                const val = $(this).attr("value")?.toLowerCase();
                if (val) {
                    if (seenOptionValues.has(val)) {
                        $(this).remove();
                    } else {
                        seenOptionValues.add(val);
                    }
                }
            });
            $("#LeaseLocationId").val(leaseId).trigger("change.select2");
        },
    });
}

// Helper function to populate AFE-related data (extracted from success callback)
function populateAFEData(data) {
    // Populate AFE Number
    if (data.AFENumber != null) {
        $("#AFENumber").val(data.AFENumber);
    } else {
        $("#AFENumber").val('');
    }

    // Handle Customer Sales Tax Type
    if ($(".hndCustomerSalesTaxTypeId").val() == undefined || $(".hndCustomerSalesTaxTypeId").val() == '') {
        $("#CustomerSalesTaxTypeId").val(data.CustomerSalesTaxTypeId);
        $("#CustomerSalesTaxTypeId").trigger("change");
    }

    // Handle Tax Percentage
    if ($(".hndTaxPercentage").val() == undefined || $(".hndTaxPercentage").val() == '' || $(".hndTaxPercentage").val() <= 0) {
        $("#lblTaxPercentage").val(data.TaxPercentage);
        $("#TaxPercentage").val(data.TaxPercentage);
    }

    // Handle Custom Tax Display
    if (data.IsCustomTax) {
        $(".divCustomTaxName").removeClass("d-none");
        $("#CustomTaxName").val(data.CustomTaxName);
    } else {
        $(".divCustomTaxName").addClass("d-none");
        $("#CustomTaxName").val('');
    }

    // Handle Customer Foreman List
    if (data.ListOfCustomerForeman != undefined && data.ListOfCustomerForeman != null) {
        const existingValues = new Set();
        $("#CustomerForemanId option").each(function () {
            const val = $(this).attr("value");
            if (val) existingValues.add(val.toUpperCase());
        });

        const newValues = new Set();
        const newOptions = ["<option value=''>-- Select --</option>"];

        for (let i = 0; i < data.ListOfCustomerForeman.length; i++) {
            const item = data.ListOfCustomerForeman[i];
            newOptions.push(`<option value='${item.Value}'>${item.Text}</option>`);
            newValues.add(item.Value.toUpperCase());
        }

        const setsAreDifferent = existingValues.size !== newValues.size ||
            [...newValues].some(val => !existingValues.has(val));

        if (setsAreDifferent) {
            $("#CustomerForemanId").empty().html(newOptions.join(''));

            const custForemanId = $('.hdnCustomerForemanId').val();
            if (custForemanId && custForemanId !== "00000000-0000-0000-0000-000000000000") {
                $("#CustomerForemanId").val(custForemanId.toUpperCase()).trigger('change');
            }
        }
    }

    // Handle Lease Location List
    if (data.ListOfLeaseLocation != undefined && data.ListOfLeaseLocation != null) {
        const existingValues = new Set();
        $("#LeaseLocationId option").each(function () {
            const val = $(this).attr("value");
            if (val) existingValues.add(val.toLowerCase());
        });

        const newValues = new Set();
        const newOptions = ["<option value=''>-- Select --</option>"];
        let isLeaseLocationExist = false;

        for (let i = 0; i < data.ListOfLeaseLocation.length; i++) {
            const item = data.ListOfLeaseLocation[i];
            newOptions.push(`<option value='${item.Value}'>${item.Text}</option>`);
            newValues.add(item.Value.toLowerCase());

            if (data.LeaseLocationId && data.LeaseLocationId.toLowerCase() === item.Value.toLowerCase()) {
                isLeaseLocationExist = true;
            }
        }

        const setsAreDifferent = existingValues.size !== newValues.size ||
            [...newValues].some(val => !existingValues.has(val));

        if (setsAreDifferent) {
            $("#LeaseLocationId").empty().html(newOptions.join(''));

            if (isLeaseLocationExist) {
                $("#LeaseLocationId").val(data.LeaseLocationId.toUpperCase()).trigger('change');
            } else {
                $("#LeaseLocationId").val(null).trigger('change');
            }
        }
    }

    // ✅ NEW: Invalidate service cache and trigger pre-loading after AFE is populated
    invalidateServiceCaches();
    preloadServiceItems();
}

// Pre-load all service items for the current AFE to optimize Service tab performance
function preloadServiceItems() {
    var afeNumber = $("#AFENumber").val();
    var customerId = $("#CustomerId").val();
    var subCustomerId = $("#SubCustomerId").val();
    var branchId = $("#BranchLocationId").val();
    var jobTypeId = $("#JobClassTypeId").val();

    // Skip if required parameters are missing
    if (!customerId || !branchId || !jobTypeId) {
        console.log("Skipping service pre-load - missing required parameters");
        return;
    }

    console.log(`Pre-loading services for AFE: ${afeNumber || 'None'}`);

    // Create cache key for pre-loaded services
    var cacheKey = `preloaded_services_${customerId}_${subCustomerId || 0}_${branchId}_${jobTypeId}_${afeNumber || 'null'}`;

    // Check if already cached
    if (jobTicketCache.get(cacheKey)) {
        console.log(`Services already pre-loaded for AFE: ${afeNumber || 'None'}`);
        return;
    }

    // Clear any existing service caches for this AFE context first
    invalidateServiceCaches();

    var _url = '/JobTicket/PreloadServiceItems';
    $.ajax({
        url: _url,
        type: 'POST',
        data: {
            customerId: customerId,
            subCustomerId: subCustomerId,
            branchId: branchId,
            jobTypeId: jobTypeId,
            afeNumber: afeNumber
        },
        success: function (result) {
            if (result && result.AllServices) {
                // Cache the pre-loaded data for 15 minutes
                jobTicketCache.set(cacheKey, result, 900000); // 15 minutes
                console.log(`✅ Pre-loaded ${result.AllServices.length} services for AFE: ${afeNumber || 'None'}`);

                // Store in global variable for quick access
                window.preloadedServiceData = result;

                // Notify any listening components that services are ready
                $(document).trigger('servicesPreloaded', [result]);
            } else {
                console.warn(`No services returned for AFE: ${afeNumber || 'None'}`);
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
            console.error(`Failed to pre-load services for AFE: ${afeNumber || 'None'}`, textStatus, errorThrown);
        }
    });
}

// Invalidate all service-related caches when AFE changes
function invalidateServiceCaches() {
    if (window.jobTicketCache) {
        // Clear service item caches
        jobTicketCache.invalidate('service_item_');
        jobTicketCache.invalidate('preloaded_services_');

        // Clear global pre-loaded data
        if (window.preloadedServiceData) {
            delete window.preloadedServiceData;
        }

        console.log('🔄 Service caches invalidated due to AFE change');
    }
}

$(document).on("change", "#BranchLocationId", function () {
    var branchLocationId = $(this).val();

    // Clear all dependent dropdowns if no branch selected
    if (!branchLocationId) {
        $("#ItemClassIds").empty().trigger("chosen:updated");
        $("#SupervisorId").empty().append("<option value=''>-- Select --</option>");
        $("#JobClassTypeId").empty().append("<option value=''>-- Select --</option>");
        $("#CustomerId").empty().append("<option value=''>-- Select --</option>");
        $("#SubCustomerId").empty().append("<option value=''>-- Select --</option>");
        $("#BillingTypeId").empty().append("<option value=''>-- Select --</option>");
        $("#CustomerForemanId").empty().append("<option value=''>-- Select --</option>");
        return;
    }

    // Cache Implementation - Phase 1: GetBranchMappingData
    const cacheKey = `branch_mapping_${branchLocationId}`;
    const cachedData = jobTicketCache.get(cacheKey);

    if (cachedData) {
        console.log(`Cache HIT for branch mapping: ${branchLocationId}`);
        populateBranchDependentDropdowns(cachedData);
        GetTaxes();
        return;
    }

    console.log(`Cache MISS for branch mapping: ${branchLocationId} - Fetching from API`);

    $.ajax({
        url: '/JobTicket/GetBranchMappingData',
        type: 'POST',
        dataType: 'json',
        data: { branchLocationId: branchLocationId },
        success: function (response) {
            if (response.Code === 200) {
                // Cache the response for 4 hours (14400000ms)
                const cacheTTL = 4 * 60 * 60 * 1000; // 4 hours
                jobTicketCache.set(cacheKey, response.Data, cacheTTL);

                console.log(`Cached branch mapping data for: ${branchLocationId}`);

                populateBranchDependentDropdowns(response.Data);
            }
        },
        error: function (xhr, status, error) {
            console.error(`GetBranchMappingData API error: ${error}`);
            // Don't cache errors - let it retry on next request
        }
    });

    GetTaxes();
});

// Helper function to populate all branch-dependent dropdowns
function populateBranchDependentDropdowns(data) {
    // Clear and populate ItemClass multiselect
    $("#ItemClassIds").empty();
    if (data.ListOfClass) {
        $.each(data.ListOfClass, function (i, item) {
            $("#ItemClassIds").append(`<option value="${item.Value}">${item.Text}</option>`);
        });
    }
    $("#ItemClassIds").trigger("chosen:updated");

    // Clear and populate Supervisor dropdown
    $("#SupervisorId").empty().append(`<option value="">-- Select --</option>`);
    if (data.ListOfSupervisor) {
        $.each(data.ListOfSupervisor, function (i, item) {
            $("#SupervisorId").append(`<option value="${item.Value}">${item.Text}</option>`);
        });
    }

    // Clear and populate Job Types dropdown
    $("#JobClassTypeId").empty().append(`<option value="">-- Select --</option>`);
    if (data.ListOfJobClassType) {
        $.each(data.ListOfJobClassType, function (i, item) {
            $("#JobClassTypeId").append(`<option data-tax="${item.IsTaxable}" value="${item.Value}">${item.Text}</option>`);
        });
    }

    // Clear and populate Customers dropdown
    $("#CustomerId").empty().append(`<option value="">-- Select --</option>`);
    if (data.ListOfCustomer) {
        $.each(data.ListOfCustomer, function (i, item) {
            $("#CustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
        });
    }
}
$(document).on("change", "#SubCustomerId", function () {

    $(this).closest('.accordion').find('.ItemClassIds').val(null).trigger('change');
    $(this).closest('.accordion').find('#BillingTypeId').val(null).trigger('change');
    GetAfeNumber();
});

$(document).on("change", "#CustomerId", function () {
    const customerId = $(this).val();

    if (!customerId) {
        $("#SubCustomerId").empty().append('<option value="">-- Select --</option>');
        $("#SubCustomerList").hide();
        return;
    }

    // Cache Implementation - Phase 2: SubCustomer Lookup
    const cacheKey = `subcustomer_${customerId}`;
    const cachedData = jobTicketCache.get(cacheKey);

    if (cachedData) {
        console.log(`Cache HIT for SubCustomer: ${customerId}`);
        populateSubCustomerDropdown(cachedData);
        return;
    }

    console.log(`Cache MISS for SubCustomer: ${customerId}`);
    $.ajax({
        url: '/JobTicket/GetSubCustomersByParent',
        type: 'POST',
        data: { parentCustomerId: customerId },
        success: function (response) {
            // Cache the response with 30-minute TTL
            jobTicketCache.set(cacheKey, response, 1800000); // 30 minutes
            populateSubCustomerDropdown(response);
        },
        error: function() {
            console.error('Failed to load SubCustomers for customer:', customerId);
            $("#SubCustomerList").hide();
        }
    });
});

function populateSubCustomerDropdown(response) {
    if (response.Code === 200 && response.Data) {
        $("#SubCustomerList").show();
        $("#SubCustomerId").empty().append('<option value="">-- Select --</option>');
        $.each(response.Data, function (i, item) {
            $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
        });
    }
    else if (response.Code === 404) {
        $("#SubCustomerList").hide();
    }
}


$(document).on("change", "#ItemClassIds", function () {
    var selectedItemClassIds = $(this).val();

    if (!selectedItemClassIds || selectedItemClassIds.length === 0) {
        $("#JobClassTypeId").empty().append(`<option value="">-- Select --</option>`);
        return;
    }

    $.ajax({
        url: '/JobTicket/GetJobClassTypesByItemClass',
        type: 'POST',
        dataType: 'json',
        traditional: true,
        data: { itemClassIds: selectedItemClassIds },
        success: function (response) {
            if (response.Code === 200) {
                $("#JobClassTypeId").empty().append(`<option value="">-- Select --</option>`);
                $.each(response.Data, function (i, item) {
                    $("#JobClassTypeId").append(`<option data-tax="${item.IsTaxable}" value="${item.Value}">${item.Text}</option>`);
                });
            }
        }
    });
});


$(document).on("change", "#JobClassTypeId", function (e) {

    if ($("#JobClassTypeId").val() == '' || $("#JobClassTypeId").val() == undefined) {
        $("#BillingTypeId").empty();
        $("#BillingTypeId").append("<option value=''>-- Select --</option>");
        return;
    }

    var JobClassTypeId = $("#JobClassTypeId").val();
    var _url = '/JobTicket/FillBillingTypeBasedOnJobType';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { jobClassTypeId: JobClassTypeId },
        success: function (response) {
            if (response.Code == 200) {

                $("#BillingTypeId").empty();
                $("#BillingTypeId").append("<option value=''>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#BillingTypeId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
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

function GetTaxes() {
    var cusId = $("#CustomerId").val();
    var jobClassTypeId = $("#JobClassTypeId").val();
    var branchLocationId = $("#BranchLocationId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    if (jobClassTypeId == undefined || jobClassTypeId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    if (branchLocationId == undefined || branchLocationId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    /*toastr.error("Please select Lease Location", "error");*/
    //    return;
    //}
    var _url = '/JobTicket/GetTaxes';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, leaseLocId: leaseId, jobClassTypeId: jobClassTypeId, branchLocationId: branchLocationId },
        success: function (res) {
            if (res.Code == 200) {
                $("#CustomerSalesTaxName").val(res.Data.CustomerSalesTaxName);
                if ($(".hndTaxPercentage").val() == undefined || $(".hndTaxPercentage").val() == '' || $(".hndTaxPercentage").val() <= 0) {
                    $("#lblTaxPercentage").val(res.Data.TaxPercentage);
                    $("#TaxPercentage").val(res.Data.TaxPercentage);
                }
                if (res.Data.IsCustomTax) {
                    $(".divCustomTaxName").removeClass("d-none");
                    $("#CustomTaxName").val(res.Data.CustomTaxName);

                }
                else {
                    $(".divCustomTaxName").addClass("d-none");
                    $("#CustomTaxName").val('');
                }

            } else {
                //toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}
function LineItemsValidation() {
    var emp = 0;
    var flt = 0;
    var equ = 0;
    var hau = 0;
    var ser = 0;
    var mat = 0;
    if (!isMobileView()) {
        $('tr.data-item').each(function () {
            if ($(this).find('div.has-error').length > 0) {
                var tableId = $(this).closest('table').attr('id');
                if (tableId == 'tblEmployee') {
                    emp++;
                }
                else if (tableId == 'tblFleet') {
                    flt++;
                }
                else if (tableId == 'tblEquipments') {
                    equ++;
                }
                else if (tableId == 'tblHaul') {
                    hau++;
                }
                else if (tableId == 'tblServices') {
                    ser++;
                }
                else if (tableId == 'tblMaterial') {
                    mat++;
                }
            }
            else {
                $('.TableTabs').css({
                    color: "#212529"
                });
            }
        });

        if (emp > 0) {
            $('#EmployeeTab').css({
                color: "red",
            });
        }
        else if (emp == 0) {
            $('#EmployeeTab').css({
                color: "#212529"
            });
        }
        if (flt > 0) {
            $('#FleetTab').css({
                color: "red",
            });
        }
        else if (flt == 0) {
            $('#FleetTab').css({
                color: "#212529"
            });
        }
        if (equ > 0) {
            $('#EquipmentTab').css({
                color: "red",
            });
        }
        else if (equ == 0) {
            $('#EquipmentTab').css({
                color: "#212529"
            });
        }
        if (hau > 0) {
            $('#HaulTab').css({
                color: "red",
            });
        }
        else if (hau == 0) {
            $('#HaulTab').css({
                color: "#212529"
            });
        }
        if (ser > 0) {
            $('#ServiceTab').css({
                color: "red",
            });
        }
        else if (ser == 0) {
            $('#ServiceTab').css({
                color: "#212529"
            });
        }
        if (mat > 0) {
            $('#MaterialTab').css({
                color: "red",
            });
        }
        else if (mat == 0) {
            $('#MaterialTab').css({
                color: "#212529"
            });
        }
    }
}

function JobTicketValidation() {
    $("#formJobTicket").validate({
        ignore: ".ignore",
        rules: {
            CustomerId: { required: true },
            SubCustomerId: { required: true },
            JobDate: { required: true },
            BillingTypeId: { required: true },
            SupervisorId: { required: true },
            CustomerForemanId: { required: true },
            JobClassTypeId: { required: true },
            LeaseLocationId: { required: true },
            BranchLocationId: { required: true },
            PurchaseOrderId: { required: true },
            ItemClassIds: { required: true },
            AFENumber: { required: true, maxlength: 100 },
            JobTicketNo: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
            if (!isMobileView())
                LineItemsValidation();
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
            $(element).next('br').remove();
            if (!isMobileView())
                LineItemsValidation();
        },
        errorPlacement: function (error, element) {
            if (element.hasClass("select2-hidden-accessible")) {
                error.insertBefore(element);
                $('<br/>').insertAfter(error);
            } else if (element.parent('.input-group').length) {
                error.insertBefore(element.parent());
                $('<br/>').insertAfter(error);
            } else {
                error.insertBefore(element);
                $('<br/>').insertAfter(error);
            }
            if (!isMobileView())
                LineItemsValidation();
        },
        invalidHandler: function (event, validator) {
            if (!isMobileView()) {
                if (validator.errorList.length) {
                    const fieldName = validator.errorList[0].element.name;
                    let message = `Please Select ${fieldName}`;
                    if (fieldName.includes("JobTicketEmployeeDetailViewModels")) {
                        message = "Please Select the required fields in employee tab";
                    } else if (fieldName.includes("JobTicketFleetDetailViewModels")) {
                        message = "Please Select the required fields in fleet tab";
                    } else if (fieldName.includes("JobTicketEquipmentsDetailViewModels")) {
                        message = "Please Select the required fields in equipment tab";
                    } else if (fieldName.includes("JobTicketHaulDetailViewModels")) {
                        message = "Please Select the required fields in haul tab";
                    } else if (fieldName.includes("JobTicketServiceDetailViewModels")) {
                        message = "Please Select the required fields in service tab";
                    } else if (fieldName.includes("JobTicketMaterialDetailViewModels")) {
                        message = "Please Select the required fields in material tab";
                    }
                    toastr.info(message, "Validation");
                }
                LineItemsValidation();
            }
        }
    });
    if (!isMobileView()) {
        var selectedText = $(".listEmpCharges option:selected").text();
        if (selectedText.toLowerCase().startsWith("hourly") || selectedText.toLowerCase().startsWith("daily")) {
            jQuery.validator.addClassRules('startTime', {
                required: true
            });
            jQuery.validator.addClassRules('endTime', {
                required: true
            });
        }
    }
    //jQuery.validator.addClassRules('listConEmployee', {
    //    required: true
    //});
    jQuery.validator.addClassRules('empHours', {
        min: 0
    });
    jQuery.validator.addClassRules('fleetHours', {
        min: 0
    });
    jQuery.validator.addClassRules('qty', {
        min: 0
    });
    jQuery.validator.addClassRules('listEmployee', {
        required: true
    });
    //jQuery.validator.addClassRules('listEquipment', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('listService', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('listHaul', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('listFleet', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('listMEmployee', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('PerDiemRequestEmployee', {
    //    required: true
    //});
    //jQuery.validator.addClassRules('Date', {
    //    required: true
    //});
    jQuery.validator.addClassRules('listEmpCharges', {
        required: true
    });
    jQuery.validator.addClassRules('item-class-dropdown', {
        required: true
    });
    jQuery.validator.addClassRules('po-dropdown', {
        required: true
    });
    jQuery.validator.addClassRules('listFleetCharges', {
        required: true
    });
    jQuery.validator.addClassRules('listEquipCharges', {
        required: true
    });
    jQuery.validator.addClassRules('employeeTitle', {
        required: true
    });
    jQuery.validator.addClassRules('item-class-dropdown-employee', {
        required: true
    });
}

function FeetIsMarkUp(that) {
    if (POFleetUOMId == undefined || POFleetUOMId == '') {

        POFleetUOMId = $(that).closest('tr').find('.POUOMforCustomerAndVendorId').val();
        POFleetUOMName = $(that).closest('tr').find('.POUOMforCustomerAndVendorName').val();
    }
    $(that).closest('tr').find('.listFleetCharges').select2();
    $(that).closest('tr').find('.listFleetCharges').select2('enable');
    $(that).closest('tr').find(".listFleetCharges option[data-IsPoUOM='true']").remove();
    $(that).closest('tr').find('.listFleetCharges').val('');
    $(that).closest('tr').find(".listFleetCharges").trigger("change");
    if (that.checked) {
        $(that).closest('tr').find('.listFleetCharges').append("<option data-IsPoUOM='true' value='" + POFleetUOMId + "'>" + POFleetUOMName + "</option>");
        $(that).closest('tr').find('.listFleetCharges').val(POFleetUOMId);
        $(that).closest('tr').find('.UOMforCustomerAndVendorId').val(POFleetUOMId);
        $(that).closest('tr').find('.listFleetCharges').select2('enable', true);
        $(that).closest('tr').find('.IsMarkUp').val(true);
        var rate = $(that).closest('tr').find('#hdnMarkup').val();
        if (rate != null || rate != "" || rate != undefined)
            $(that).closest('tr').find('.fleetRate').val(parseFloat(rate).toFixed(2));
        else
            $(that).closest('tr').find('.fleetRate').val(0.00);

        CalculationTaxForFleet(that);
    } else {
        $(that).closest('tr').find('.IsMarkUp').val(false);
        $(that).closest('tr').find('.fleetRate').val(0.00);
    }

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxable(that, JobClassType);

    ItemTotal(that);
}

function EquipIsMarkUp(that, type) {
    var id;
    var name;
    if (type == "Equpment") {
        if (POEquipmentUOMId == undefined || POEquipmentUOMId == '') {
            POEquipmentUOMId = $(that).closest('tr').find('.POUOMforCustomerAndVendorId').val();
            POEquipmentUOMName = $(that).closest('tr').find('.POUOMforCustomerAndVendorName').val();
            id = POEquipmentUOMId;
            name = POEquipmentUOMName;
        }
        else {
            id = POEquipmentUOMId;
            name = POEquipmentUOMName;
        }
    }
    else if (type == "Haul") {
        if (POHaulUOMId == undefined || POHaulUOMId == '') {
            POHaulUOMId = $(that).closest('tr').find('.POUOMforCustomerAndVendorId').val();
            POHaulUOMName = $(that).closest('tr').find('.POUOMforCustomerAndVendorName').val();
            id = POHaulUOMId;
            name = POHaulUOMName;
        }
        else {
            id = POHaulUOMId;
            name = POHaulUOMName;
        }
    }
    else if (type == "Service") {
        if (POServiceUOMId == undefined || POServiceUOMId == '') {
            POServiceUOMId = $(that).closest('tr').find('.POUOMforCustomerAndVendorId').val();
            POServiceUOMName = $(that).closest('tr').find('.POUOMforCustomerAndVendorName').val();
            id = POServiceUOMId;
            name = POServiceUOMName;
        }
        else {
            id = POServiceUOMId;
            name = POServiceUOMName;
        }
    }
    else if (type == "Material") {
        if (POMaterialUOMId == undefined || POMaterialUOMId == '') {
            POMaterialUOMId = $(that).closest('tr').find('.POUOMforCustomerAndVendorId').val();
            POMaterialUOMName = $(that).closest('tr').find('.POUOMforCustomerAndVendorName').val();
            id = POMaterialUOMId;
            name = POMaterialUOMName;
        }
        else {
            id = POMaterialUOMId;
            name = POMaterialUOMName;
        }
    }
    $(that).closest('tr').find('.listEquipCharges').select2();
    $(that).closest('tr').find('.listEquipCharges').select2('enable');
    $(that).closest('tr').find(".listEquipCharges option[data-IsPoUOM='true']").remove();
    $(that).closest('tr').find('.listEquipCharges').val('');
    $(that).closest('tr').find(".listEquipCharges").trigger("change");
    if (that.checked) {
        $(that).closest('tr').find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + id + "'>" + name + "</option>");
        $(that).closest('tr').find('.listEquipCharges').val(id);
        $(that).closest('tr').find('.UOMforCustomerAndVendorId').val(id);
        $(that).closest('tr').find('.listEquipCharges').select2('enable', true);
        $(that).closest('tr').find('.IsMarkUp').val(true);
        var rate = $(that).closest('tr').find('#hdnMarkup').val();
        if (rate != null || rate != "" || rate != undefined)
            $(that).closest('tr').find('.employeeRate').val(parseFloat(rate).toFixed(2));
        else
            $(that).closest('tr').find('.employeeRate').val(0.00);

        CalculationTaxesPOS(that, false, 0);
    } else {
        $(that).closest('tr').find('.IsMarkUp').val(false);
        $(that).closest('tr').find('.employeeRate').val(0.00);
    }

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxable(that, JobClassType);

    ItemTotalEqupment(that);
}

function dvHidetblclearAll() {
    //$('.dvEquipmentsPODDL').hide();
    //$('.dvHaulPODDL').hide();
    //$('.dvServicePODDL').hide();
    //$('.dvMaterialPODDL').hide();
    //$('.dvFleetsPODDL').hide();

    $('#tblEmployee tbody').html("");
    $('#tblEquipments tbody').html("");
    $('#tblHaul tbody').html("");
    $('#tblServices tbody').html("");
    $('#tblMaterial tbody').html("");
    $('#tblFleet tbody').html("");

    equipmentPoList = [];
    fleetPoList = [];
    haulPoList = [];
    servicePoList = [];
    materialPoList = [];

    /*customerFleetUOMList = [];*/
    /*customerEquipmentUOMList = [];*/
    /*  customerhaulUOMList = [];*/
    /*customerserviceUOMList = [];*/
    /*customermaterialUOMList = [];*/
}

function dvHidetblclearAllCard() {
    //$('.dvEquipmentsPODDL').hide();
    //$('.dvHaulPODDL').hide();
    //$('.dvServicePODDL').hide();
    //$('.dvMaterialPODDL').hide();
    //$('.dvFleetsPODDL').hide();

    $('#mobileviewjtemp').html("");
    $('#mobileviewjtfleet').html("");
    $('#mobileviewjtequip').html("");
    $('#mobileviewjthaul').html("");
    $('#mobileviewjtservice').html("");
    $('#mobileviewjtmaterial').html("");

    equipmentPoList = [];
    fleetPoList = [];
    haulPoList = [];
    servicePoList = [];
    materialPoList = [];
}



function clearTRValue(that) {
    $(that).closest('tr').find('.listEquipCharges').removeAttr("disabled", "disabled");
    $(that).closest('tr').find('.IsMarkUp').removeAttr("disabled", "disabled");
    $(that).closest('tr').find('.IsMarkUp').attr('checked', false);
    $(that).closest('tr').find('#hdnMarkup').val('');
}


///////////////////////////  New Code Start  15-06-2023 ///////////////////////////////////

$(document).ready(function () {

    let jobTicketList = $("#JobTicketGrid").data("kendoGrid");
    let approvedList = $("#ApprovedJobTicketGrid").data("kendoGrid");
    let invoiceTrackerList = $("#InvoiceTrackerGrid").data("kendoGrid");

    bindGridHeaderClickEvent(jobTicketList);
    bindGridHeaderClickEvent(approvedList);
    bindGridHeaderClickEvent(invoiceTrackerList);
    /////////////////////////  Fleet /////////////////////////////////
    $("#btnAddNewFleet").click(function () {
        $('#btnAddNewFleet').css('pointer-events', 'none');
        /*$("#divLoading").show();*/

        var branchId = $("#BranchLocationId").val();
        if (branchId == undefined || branchId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewFleet').css('pointer-events', 'unset');
            toastr.info("Please select Branch Location", "Validation");
            return;
        }

        var cusId = $("#CustomerId").val();
        if (cusId == undefined || cusId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewFleet').css('pointer-events', 'unset');
            toastr.info("Please select Customer", "Validation");
            return;
        }

        //var ItemCategories = $("#ItemClassId").val()

        //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
        //    /*$("#divLoading").hide();*/
        //    $('#btnAddNewFleet').css('pointer-events', 'unset');
        //    toastr.info("Please select at least one Item Class.", "Validation");
        //    return;
        //}

        var billTId = $("#BillingTypeId").val();
        if (billTId == undefined || billTId == "") {
            $('#btnAddNewFleet').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select BillType", "Validation");
            return;
        }
        //var leaseId = $("#LeaseLocationId").val();
        //if (leaseId == undefined || leaseId == "") {
        //    $('#btnAddNewFleet').css('pointer-events', 'unset');
        //    $("#divLoading").hide();
        //    toastr.info("Please select Lease Location", "Validation");
        //    return;
        //}

        var JobClassTypeId = $("#JobClassTypeId").val();
        if (JobClassTypeId == undefined || JobClassTypeId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewFleet').css('pointer-events', 'unset');
            toastr.info("Please select Job Type", "Validation");
            return;
        }

        if ($("#tblFleet tr:last #FleetPOListIds").val() == '') {
            $('#btnAddNewFleet').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select purchase order and fleet.", "Validation");
            return;
        }

        $("#tblFleet tr:last #FleetPOListIds").css("pointer-events", "none");
        $("#tblFleet tr:last #FleetPOListIds").attr('readonly', true);
        //$('#tblFleet tr:last .ddllistFleet').select2('enable', false);
        //$('#tblFleet tr:last .ddllistFleet').css('pointer-events', 'none');

        /*if (fleetPoList.length <= 0 && $("#tblFleet tr:last #FleetPOListIds").val() == undefined) {*/
        //GetPOListFleet();
        /*}*/

        SetFleetPoBlankItemToGrid();

        /*$("#divLoading").hide();*/
    });

    /////////////////////////  Equipment /////////////////////////////////
    $("#btnAddNewEquipments").click(function () {
        $('#btnAddNewEquipments').css('pointer-events', 'none');
        /*$("#divLoading").show();*/

        var branchId = $("#BranchLocationId").val();
        if (branchId == undefined || branchId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewEquipments').css('pointer-events', 'unset');
            toastr.info("Please select Branch Location", "Validation");
            return;
        }

        var cusId = $("#CustomerId").val();
        if (cusId == undefined || cusId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewEquipments').css('pointer-events', 'unset');
            toastr.info("Please select Customer", "Validation");
            return;
        }

        //var ItemCategories = $("#ItemClassId").val()

        //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
        //    /*$("#divLoading").hide();*/
        //    $('#btnAddNewEquipments').css('pointer-events', 'unset');
        //    toastr.info("Please select at least one Item Class.", "Validation");
        //    return;
        //}

        var billTId = $("#BillingTypeId").val();
        if (billTId == undefined || billTId == "") {
            $('#btnAddNewEquipments').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select BillType", "Validation");
            return;
        }
        //var leaseId = $("#LeaseLocationId").val();
        //if (leaseId == undefined || leaseId == "") {
        //    $('#btnAddNewEquipments').css('pointer-events', 'unset');
        //    $("#divLoading").hide();
        //    toastr.info("Please select Lease Location", "Validation");
        //    return;
        //}

        var JobClassTypeId = $("#JobClassTypeId").val();
        if (JobClassTypeId == undefined || JobClassTypeId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewEquipments').css('pointer-events', 'unset');
            toastr.info("Please select Job Type", "Validation");
            return;
        }

        if ($("#tblEquipments tr:last .EquipmentsPOListIds").val() == '') {
            $('#btnAddNewEquipments').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select purchase order and equipment.", "Validation");
            return;
        }

        $("#tblEquipments tr:last .EquipmentsPOListIds").css("pointer-events", "none");
        $("#tblEquipments tr:last .EquipmentsPOListIds").attr('readonly', true);
        //$('#tblEquipments tr:last .ddllistEquipment').select2('enable', false);
        //$('#tblEquipments tr:last .ddllistEquipment').css('pointer-events', 'none');

        //if (equipmentPoList.length <= 0 && $("#tblEquipments tr:last .EquipmentsPOListIds").val() == undefined) {
        //    GetPOListEquipment();
        //}

        SetEqupmentPoBlankItemToGrid();
        /*$("#divLoading").hide();*/
    });

    /////////////////////////  Haul /////////////////////////////////
    $("#btnAddNewHaul").click(function () {
        $('#btnAddNewHaul').css('pointer-events', 'none');
        /*$("#divLoading").show();*/

        var branchId = $("#BranchLocationId").val();
        if (branchId == undefined || branchId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewHaul').css('pointer-events', 'unset');
            toastr.info("Please select Branch Location", "Validation");
            return;
        }

        var cusId = $("#CustomerId").val();
        if (cusId == undefined || cusId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewHaul').css('pointer-events', 'unset');
            toastr.info("Please select Customer", "Validation");
            return;
        }

        //var ItemCategories = $("#ItemClassId").val()

        //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
        //    /*$("#divLoading").hide();*/
        //    $('#btnAddNewHaul').css('pointer-events', 'unset');
        //    toastr.info("Please select at least one Item Class.", "Validation");
        //    return;
        //}

        var billTId = $("#BillingTypeId").val();
        if (billTId == undefined || billTId == "") {
            $('#btnAddNewHaul').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select BillType", "Validation");
            return;
        }

        //var leaseId = $("#LeaseLocationId").val();
        //if (leaseId == undefined || leaseId == "") {
        //    $('#btnAddNewHaul').css('pointer-events', 'unset');
        //    $("#divLoading").hide();
        //    toastr.info("Please select Lease Location", "Validation");
        //    return;
        //}

        var JobClassTypeId = $("#JobClassTypeId").val();
        if (JobClassTypeId == undefined || JobClassTypeId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewHaul').css('pointer-events', 'unset');
            toastr.info("Please select Job Type", "Validation");
            return;
        }

        //$("#tblEquipments tr:last .EquipmentsPOListIds").empty();
        if ($("#tblHaul tr:last #HaulPOListIds").val() == '' || $("#tblHaul tr:last .ddllistHaul ").val() == '') {
            $('#btnAddNewHaul').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select purchase order and haul.", "Validation");
            return;
        }

        $("#tblHaul tr:last #HaulPOListIds").css("pointer-events", "none");
        $("#tblHaul tr:last #HaulPOListIds").attr('readonly', true);
        //$('#tblHaul tr:last .ddllistHaul').select2('enable', false);
        //$('#tblHaul tr:last .ddllistHaul').css('pointer-events', 'none');

        //if (haulPoList.length <= 0 && $("#tblHaul tr:last #HaulPOListIds").val() == undefined) {
        //    GetPOListHaul();
        //}

        SetHaulPoBlankItemToGrid();
        /*$("#divLoading").hide();*/
    });

    /////////////////////////  Service /////////////////////////////////
    $("#btnAddNewService").click(function () {
        $('#btnAddNewService').css('pointer-events', 'none');
        /*$("#divLoading").show();*/

        var branchId = $("#BranchLocationId").val();
        if (branchId == undefined || branchId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewService').css('pointer-events', 'unset');
            toastr.info("Please select Branch Location", "Validation");
            return;
        }

        var cusId = $("#CustomerId").val();
        if (cusId == undefined || cusId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewService').css('pointer-events', 'unset');
            toastr.info("Please select Customer", "Validation");
            return;
        }

        //var ItemCategories = $("#ItemClassId").val()

        //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
        //    /*$("#divLoading").hide();*/
        //    $('#btnAddNewService').css('pointer-events', 'unset');
        //    toastr.info("Please select at least one Item Class.", "Validation");
        //    return;
        //}

        var billTId = $("#BillingTypeId").val();
        if (billTId == undefined || billTId == "") {
            $('#btnAddNewService').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select BillType", "Validation");
            return;
        }
        //var leaseId = $("#LeaseLocationId").val();
        //if (leaseId == undefined || leaseId == "") {
        //    $('#btnAddNewService').css('pointer-events', 'unset');
        //    $("#divLoading").hide();
        //    toastr.info("Please select Lease Location", "Validation");
        //    return;
        //}

        var JobClassTypeId = $("#JobClassTypeId").val();
        if (JobClassTypeId == undefined || JobClassTypeId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewService').css('pointer-events', 'unset');
            toastr.info("Please select Job Type", "Validation");
            return;
        }

        //$("#tblEquipments tr:last .EquipmentsPOListIds").empty();
        if ($("#tblServices tr:last .ServicesPOListIds").val() == '' || $("#tblServices tr:last .ddllistService ").val() == '') {
            $('#btnAddNewService').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select purchase order and Service.", "Validation");
            return;
        }

        $("#tblServices tr:last .ServicesPOListIds").css("pointer-events", "none");
        $("#tblServices tr:last .ServicesPOListIds").attr('readonly', true);
        //$('#tblServices tr:last .ddllistService').select2('enable', false);
        //$('#tblServices tr:last .ddllistService').css('pointer-events', 'none');

        //if (servicePoList.length <= 0 && $("#tblServices tr:last .ServicesPOListIds").val() == undefined) {
        //    GetPOListService();
        //}

        SetServicePoBlankItemToGrid();
        /*$("#divLoading").hide();*/
    });

    /////////////////////////  Material /////////////////////////////////
    $("#btnAddNewMaterial").click(function () {
        $('#btnAddNewMaterial').css('pointer-events', 'none');
        /*$("#divLoading").show();*/

        var branchId = $("#BranchLocationId").val();
        if (branchId == undefined || branchId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewMaterial').css('pointer-events', 'unset');
            toastr.info("Please select Branch Location", "Validation");
            return;
        }

        var cusId = $("#CustomerId").val();
        if (cusId == undefined || cusId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewMaterial').css('pointer-events', 'unset');
            toastr.info("Please select Customer", "Validation");
            return;
        }

        //var ItemCategories = $("#ItemClassId").val()

        //if (ItemCategories == undefined || ItemCategories == null || ItemCategories == '') {
        //    /*$("#divLoading").hide();*/
        //    $('#btnAddNewMaterial').css('pointer-events', 'unset');
        //    toastr.info("Please select at least one Item Class.", "Validation");
        //    return;
        //}

        var billTId = $("#BillingTypeId").val();
        if (billTId == undefined || billTId == "") {
            $('#btnAddNewMaterial').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select BillType", "Validation");
            return;
        }
        //var leaseId = $("#LeaseLocationId").val();
        //if (leaseId == undefined || leaseId == "") {
        //    $('#btnAddNewMaterial').css('pointer-events', 'unset');
        //    $("#divLoading").hide();
        //    toastr.info("Please select Lease Location", "Validation");
        //    return;
        //}

        var JobClassTypeId = $("#JobClassTypeId").val();
        if (JobClassTypeId == undefined || JobClassTypeId == "") {
            /*$("#divLoading").hide();*/
            $('#btnAddNewMaterial').css('pointer-events', 'unset');
            toastr.info("Please select Job Type", "Validation");
            return;
        }

        //$("#tblEquipments tr:last .EquipmentsPOListIds").empty();
        if ($("#tblMaterial tr:last #MaterialPOListIds").val() == '' || $("#tblMaterial tr:last .ddllistMaterial ").val() == '') {
            $('#btnAddNewMaterial').css('pointer-events', 'unset');
            /*$("#divLoading").hide();*/
            toastr.info("Please select purchase order and material.", "Validation");
            return;
        }

        $("#tblMaterial tr:last #MaterialPOListIds").css("pointer-events", "none");
        $("#tblMaterial tr:last #MaterialPOListIds").attr('readonly', true);
        //$('#tblMaterial tr:last .ddllistMaterial').select2('enable', false);
        //$('#tblMaterial tr:last .ddllistMaterial').css('pointer-events', 'none');

        //if (materialPoList.length <= 0 && $("#tblMaterial tr:last #MaterialPOListIds").val() == undefined) {
        //    GetPOListMaterial();
        //}

        SetMaterialPoBlankItemToGrid();
        /*$("#divLoading").hide();*/
    });

});

///////////////////         -- Fleet --        /////////////////////
/*customerFleetUOMList = [];*/
fleetPoList = [];
function GetPOListFleet() {
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    /*toastr.error("Please select Lease Location", "error");*/
    //    return;
    //}

    var _url = '/JobTicket/FillFleetPurchaseOrderNo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, projectId: ProjectId },
        async: false,
        success: function (res) {
            if (res.Code == 200) {
                $.each(res.Data.ListOfFleetPurchaseOrder, function (key, value) {
                    fleetPoList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                });
                //$.each(res.Data.ListOfRateType, function (key, value) {
                //    customerFleetUOMList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                //});
            } else {
                /*toastr.error("Error while get AFE Number data", "error");*/
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}

function SetFleetPoBlankItemToGrid() {
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var supId = $("#SupervisorId").val();
    var isMobileView = window.innerWidth < 768;
    var branchId = $("#BranchLocationId").val();
    var subCusId = $("#SubCustomerId").val();
    var BillingTypeId = $("#BillingTypeId").val();
    var CustomerForemanId = $("#CustomerForemanId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }
    if (supId == undefined || supId == "") {
        toastr.info("Please select Supervisor", "Validation");
        return;
    }
    if (cusId == undefined || cusId == "") {
        toastr.info("Please select Customer", "Validation");
        return;
    }
    if (subCusId == undefined || subCusId == "") {
        toastr.info("Please select SubCustomer", "Validation");
        return;
    }
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        toastr.info("Please select Job Type", "Validation");
        return;
    }
    if (BillingTypeId == undefined || BillingTypeId == "") {
        toastr.info("Please select Billing Type", "Validation");
        return;
    }
    if (CustomerForemanId == undefined || CustomerForemanId == "") {
        toastr.info("Please select Customer Representative", "Validation");
        return;
    }
    var _url = '/JobTicket/AddBlankFleetList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { custId: cusId, branchId: branId, projectId: ProjectId, jobTypeId: JobClassTypeId },
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewFleet').css('pointer-events', 'unset');
            $('#tblFleet tbody').append(result);

            /*$("#tblFleet tr:last #FleetPOListIds").empty();*/
            // $("#tblFleet tr:last #FleetPOListIds").append("<option value='' selected>-- Select --</option>");
            //$.each(fleetPoList, function (key, value) {
            //    $("#tblFleet tr:last #FleetPOListIds").append("<option data-isasset=" + value.IsAsset + " value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            $('#tblFleet tbody tr').each(function () {
                var value = $(this).find('#FleetPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblFleet tr:last #FleetPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblFleet tr:last #FleetPOListIds").val('');

            //$("#tblFleet tr:last .listFleetCharges").empty();
            //$("#tblFleet tr:last .listFleetCharges").append("<option value='' selected>-- Select --</option>");
            //$.each(customerFleetUOMList, function (key, value) {
            //    $("#tblFleet tr:last .listFleetCharges").append("<option value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            /*$("#tblFleet tr:last .listFleetCharges").val('');*/

            $(".listFleetCharges").select2();
            $("#tblFleet tr:last .item-class-dropdown").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

var POFleetUOMId;
var POFleetUOMName;

function GetFleetPOItemData(that) {
    $(that).closest('tr').find('.listFleetCharges').empty();
    $(that).closest('tr').find('.listFleetCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var isAsset = false;
    if ($(that).closest('tr').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('tr').find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }


    var FleetId = $(that).val().split(',')[1];
    var cusId = $("#SubCustomerId").val();

    var _url = '/JobTicket/GetFleetPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { equipmentId: FleetId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            console.log("result", result);
            if (result == "") {
                POFleetUOMId = '';
                POFleetUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                POFleetUOMId = '';
                POFleetUOMName = '';
                $(that).closest('tr').find('.fleetHours').val(0);
                $(that).closest('tr').find('.fleetRate').val(0.00);
                $(that).closest('tr').find('#hdnMarkup').val('');
            }
            else {
                if (result.Data.ListOfRateType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfRateType.length; i++) {
                        $(that).closest('tr').find('.listFleetCharges').append("<option value='" + result.Data.ListOfRateType[i].Value + "'>" + result.Data.ListOfRateType[i].Text + "</option>");
                    }
                }

                $(that).closest('tr').find('.fleetHours').val(result.Data.Hours);
                POFleetUOMId = result.Data.UOMforCustomerAndVendorId;
                POFleetUOMName = result.Data.UOMforCustomerAndVendorName;
                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest('tr').find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest('tr').find('.fleetRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest('tr').find('.listFleetCharges').append("<option data-IsPoUOM='true' value='" + POFleetUOMId + "'>" + POFleetUOMName + "</option>");
                            $(that).closest('tr').find('.listFleetCharges').val(POFleetUOMId);
                            $(that).closest('tr').find('.UOMforCustomerAndVendorId').val(POFleetUOMId);
                            $(that).closest('tr').find('.listFleetCharges').select2('enable', true);
                        }
                    }
                }
                $(that).closest('tr').find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest('tr').find('.MarkUpAmount').val(result.Data.Rate);

                //remove bind po item in list.
                fleetPoList = fleetPoList.filter(function (elem) {
                    return elem.value != POId + ',' + FleetId.toUpperCase();
                });

                $(that).closest('tr').find('#hdnFleetId').val(FleetId);
                $(that).closest('tr').find('#hdnPOId').val(POId);

                $(that).closest('tr').find('.itemId').val(FleetId);
                $(that).closest('tr').find('.PoId').val(POId);
                $(that).closest('tr').find('.IsAsset').val(isAsset);
            }

            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxable(that, JobClassType);

            ItemTotal(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SetFleetRate(that) {
    if ($(that).closest('tr').find('.IsMarkUp').is(":checked") || $(that).closest('tr').find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest('tr').find('.fleetRate').val(0.00);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest('tr').find('.listFleetCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest('tr').find('.listFleetCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest('tr').find(".fleetHours").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest('tr').find("#FleetPOListIds") != undefined && $(that).closest('tr').find(".EquipmentsPOListIds") == '') {
        itemId = $(that).closest('tr').find("#FleetPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest('tr').find("#FleetPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest('tr').find(".itemId").val();
        purchaseOrderId = $(that).closest('tr').find(".PoId").val();
    }

    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest('tr').find('.fleetRate').val(0.00);
        $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var subCus = $("#SubCustomerId").val();
    $.ajax({
        type: "GET",
        data: { customerId: subCus, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetEquipmentItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find('.fleetRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest('tr').find('.fleetRate').val(0.00);
                $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
                $(that).closest('tr').find(".txtTaxAmount").val(0);
            }
            JobClassTaxable(that, JobClassType);
            ItemTotal(that);
        },
        error: function (e) {
            $(that).closest('tr').find('.fleetRate').val(0.00);
            $(that).closest('tr').find(".IsTaxApply").attr('checked', false);
            $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
            $(that).closest('tr').find(".txtTaxAmount").val(0);
        }
    });
}

///////////////////         -- Equipment --        /////////////////////
/*customerEquipmentUOMList = [];*/
equipmentPoList = [];
function GetPOListEquipment() {
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    /*toastr.error("Please select Lease Location", "error");*/
    //    return;
    //}

    var _url = '/JobTicket/FillEquipmentPurchaseOrderNo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, projectId: ProjectId },
        async: false,
        beforeSend: function () {
            $("#divLoading").css("display", "block");
        },
        success: function (res) {
            if (res.Code == 200) {
                $.each(res.Data.ListOfEquipmentTypePurchaseOrder, function (key, value) {
                    equipmentPoList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                });
                //$.each(res.Data.ListOfRateType, function (key, value) {
                //    customerEquipmentUOMList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                //});
            } else {
                /*toastr.error("Error while get AFE Number data", "error");*/
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}
//function GetPOListEquipment() {
//    var customerId = $("#CustomerId").val();
//    var branchId = $("#BranchLocationId").val();
//    var projectId = $("#ProjectId").val();
//    var jobClassTypeId = $("#JobClassTypeId").val();

//    if (!customerId) {
//        toastr.error("Please select Customer");
//        return;
//    }

//    fetchPOItems(customerId, branchId, projectId, null, jobClassTypeId, function (response) {
//        equipmentPoList = [];
//        $.each(response, function (key, value) {
//            equipmentPoList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
//        });
//    });
//}

function SetEqupmentPoBlankItemToGrid() {
    var JobClassTypeId = $("#JobClassTypeId").val()
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var supId = $("#SupervisorId").val();
    var isMobileView = window.innerWidth < 768;
    var branchId = $("#BranchLocationId").val();
    var subCusId = $("#SubCustomerId").val();
    var BillingTypeId = $("#BillingTypeId").val();
    var CustomerForemanId = $("#CustomerForemanId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }
    if (supId == undefined || supId == "") {
        toastr.info("Please select Supervisor", "Validation");
        return;
    }
    if (cusId == undefined || cusId == "") {
        toastr.info("Please select Customer", "Validation");
        return;
    }
    if (subCusId == undefined || subCusId == "") {
        toastr.info("Please select SubCustomer", "Validation");
        return;
    }
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        toastr.info("Please select Job Type", "Validation");
        return;
    }
    if (BillingTypeId == undefined || BillingTypeId == "") {
        toastr.info("Please select Billing Type", "Validation");
        return;
    }
    if (CustomerForemanId == undefined || CustomerForemanId == "") {
        toastr.info("Please select Customer Representative", "Validation");
        return;
    }
    var _url = '/JobTicket/AddBlankEquipmentList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, jobTypeId: JobClassTypeId },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewEquipments').css('pointer-events', 'unset');
            $('#tblEquipments tbody').append(result);

            //$("#tblEquipments tr:last .EquipmentsPOListIds").empty();
            //$("#tblEquipments tr:last .EquipmentsPOListIds").append("<option value='' selected>-- Select --</option>");
            //$.each(equipmentPoList, function (key, value) {
            //    $("#tblEquipments tr:last .EquipmentsPOListIds").append("<option data-isasset=" + value.IsAsset + " value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            $('#tblEquipments tbody tr').each(function () {
                var value = $(this).find('.EquipmentsPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblEquipments tr:last .EquipmentsPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblEquipments tr:last .EquipmentsPOListIds").val('');

            //$("#tblEquipments tr:last .listEquipCharges").empty();
            //$("#tblEquipments tr:last .listEquipCharges").append("<option value='' selected>-- Select --</option>");
            //$.each(customerEquipmentUOMList, function (key, value) {
            //    $("#tblEquipments tr:last .listEquipCharges").append("<option value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            /*$("#tblEquipments tr:last .listEquipCharges").val('');*/

            $(".listEquipCharges").select2();
            $("#tblEquipments tr:last .item-class-dropdown").select2();
            // $("#tblEquipments tr:last .po-dropdown").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

var POEquipmentUOMId;
var POEquipmentUOMName;
function GetEquipmentPOItemData(that) {
    //$("#tblEquipments tr:last .po-dropdown").select2();
    $(that).closest('tr').find('.listEquipCharges').empty();
    $(that).closest('tr').find('.listEquipCharges').append("<option value>-- Select --</option>");
    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var isAsset = false;
    if ($(that).closest('tr').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('tr').find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }
    var EquipmentId = $(that).val().split(',')[1];
    var cusId = $("#CustomerId").val();

    if (EquipmentId == '') {
        $(that).closest('tr').find('.IsMarkUp').attr('checked', false);
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find('.IsTaxApply').attr('checked', false);
    }

    var subCusId = $('#SubCustomerId').val();
    var _url = '/JobTicket/GetEquipmentPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { equipmentId: EquipmentId, purchaseId: POId, projectId: ProjectId, custId: subCusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POEquipmentUOMId = '';
                POEquipmentUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                POEquipmentUOMId = '';
                POEquipmentUOMName = '';
                $(that).closest('tr').find('.qty').val(0);
                $(that).closest('tr').find('.employeeRate').val(0.00);
                $(that).closest('tr').find('#hdnMarkup').val('');
            }
            else {
                clearTRValue(that);

                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest('tr').find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }
                $(that).closest('tr').find('.qty').val(result.Data.Quantity);
                POEquipmentUOMId = result.Data.UOMforCustomerAndVendorId;
                POEquipmentUOMName = result.Data.UOMforCustomerAndVendorName;
                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest('tr').find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest('tr').find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest('tr').find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POEquipmentUOMId + "'>" + POEquipmentUOMName + "</option>");
                            $(that).closest('tr').find('.listEquipCharges').val(POEquipmentUOMId);
                            $(that).closest('tr').find('.UOMforCustomerAndVendorId').val(POEquipmentUOMId);
                            $(that).closest('tr').find('.listEquipCharges').select2('enable', true);
                        }
                    }
                }

                $(that).closest('tr').find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest('tr').find('.MarkUpAmount').val(result.Data.Rate);

                //remove bind po item in list.
                //equipmentPoList = equipmentPoList.filter(function (elem) {
                //    return elem.value != POId + ',' + EquipmentId.toUpperCase();
                //});

                $(that).closest('tr').find('#hdnEquipmentId').val(EquipmentId);
                $(that).closest('tr').find('#hdnPOId').val(POId);

                $(that).closest('tr').find('.itemId').val(EquipmentId);
                $(that).closest('tr').find('.PoId').val(POId);
                $(that).closest('tr').find('.IsAsset').val(isAsset);
            }
            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxable(that, JobClassType);

            ItemTotalEqupment(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SetEquipmentRate(that) {

    if ($(that).closest('tr').find('.IsMarkUp').is(":checked") || $(that).closest('tr').find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest('tr').find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();
    var itemId;
    var purchaseOrderId;
    if ($(that).closest('tr').find(".EquipmentsPOListIds") != undefined && $(that).closest('tr').find(".EquipmentsPOListIds") == '') {
        itemId = $(that).closest('tr').find(".EquipmentsPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest('tr').find(".EquipmentsPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest('tr').find(".itemId").val();
        purchaseOrderId = $(that).closest('tr').find(".PoId").val();
    }

    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var subCustId = $("#SubCustomerId").val();
    $.ajax({
        type: "GET",
        data: { customerId: subCustId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetEquipmentItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest('tr').find('.employeeRate').val(0.00);
                $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
                $(that).closest('tr').find(".txtTaxAmount").val(0);
            }
            JobClassTaxable(that, JobClassType);
            ItemTotalEqupment(that);
        },
        error: function (e) {
            $(that).closest('tr').find('.employeeRate').val(0.00);
            $(that).closest('tr').find(".IsTaxApply").attr('checked', false);
            $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
            $(that).closest('tr').find(".txtTaxAmount").val(0);
        }
    });

}

///////////////////         -- Haul --        /////////////////////
haulPoList = [];
/*customerhaulUOMList = [];*/
function GetPOListHaul() {
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    /*toastr.error("Please select Lease Location", "error");*/
    //    return;
    //}

    var _url = '/JobTicket/FillHaulPurchaseOrderNo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, projectId: ProjectId },
        async: false,
        success: function (res) {
            if (res.Code == 200) {
                $.each(res.Data.ListOfHaulPurchaseOrder, function (key, value) {
                    haulPoList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                });
                //$.each(res.Data.ListOfRateType, function (key, value) {
                //    customerhaulUOMList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                //});
            } else {
                /*toastr.error("Error while get AFE Number data", "error");*/
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}

function SetHaulPoBlankItemToGrid() {
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var supId = $("#SupervisorId").val();
    var isMobileView = window.innerWidth < 768;
    var branchId = $("#BranchLocationId").val();
    var subCusId = $("#SubCustomerId").val();
    var BillingTypeId = $("#BillingTypeId").val();
    var CustomerForemanId = $("#CustomerForemanId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }
    if (supId == undefined || supId == "") {
        toastr.info("Please select Supervisor", "Validation");
        return;
    }
    if (cusId == undefined || cusId == "") {
        toastr.info("Please select Customer", "Validation");
        return;
    }
    if (subCusId == undefined || subCusId == "") {
        toastr.info("Please select SubCustomer", "Validation");
        return;
    }
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        toastr.info("Please select Job Type", "Validation");
        return;
    }
    if (BillingTypeId == undefined || BillingTypeId == "") {
        toastr.info("Please select Billing Type", "Validation");
        return;
    }
    if (CustomerForemanId == undefined || CustomerForemanId == "") {
        toastr.info("Please select Customer Representative", "Validation");
        return;
    }
    var _url = '/JobTicket/AddBlankHaulList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, jobTypeId: JobClassTypeId },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewHaul').css('pointer-events', 'unset');
            $('#tblHaul tbody').append(result);

            //$("#tblHaul tr:last #HaulPOListIds").empty();
            //$("#tblHaul tr:last #HaulPOListIds").append("<option value='' selected>-- Select --</option>");
            //$.each(haulPoList, function (key, value) {
            //    $("#tblHaul tr:last #HaulPOListIds").append("<option data-isasset=" + value.IsAsset + " value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            $('#tblHaul tbody tr').each(function () {
                var value = $(this).find('#HaulPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblHaul tr:last #HaulPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblHaul tr:last #HaulPOListIds").val('');
            $("#tblHaul tr:last #HaulPOListIds").val('');

            //$("#tblHaul tr:last .listEquipCharges").empty();
            //$("#tblHaul tr:last .listEquipCharges").append("<option value='' selected>-- Select --</option>");
            //$.each(customerhaulUOMList, function (key, value) {
            //    $("#tblHaul tr:last .listEquipCharges").append("<option value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            /*$("#tblHaul tr:last .listEquipCharges").val('');*/

            //$(".ddllistEquipment").select2();
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}


var POHaulUOMId;
var POHaulUOMName;
function GetHaulPOItemData(that) {
    $(that).closest('tr').find('.listEquipCharges').empty();
    $(that).closest('tr').find('.listEquipCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];
    var isAsset = false;
    if ($(that).closest('tr').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('tr').find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }

    var HaulId = $(that).val().split(',')[1];

    var cusId = $("#CustomerId").val();

    var _url = '/JobTicket/GetHaulPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { haulId: HaulId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POHaulUOMId = '';
                POHaulUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                POHaulUOMId = '';
                POHaulUOMName = '';
                $(that).closest('tr').find('.qty').val(0);
                $(that).closest('tr').find('.employeeRate').val(0, 00);
                $(that).closest('tr').find('#hdnMarkup').val('');
            }
            else {
                clearTRValue(that);

                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest('tr').find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }

                $(that).closest('tr').find('.qty').val(result.Data.Quantity);
                POHaulUOMId = result.Data.UOMforCustomerAndVendorId;
                POHaulUOMName = result.Data.UOMforCustomerAndVendorName;

                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest('tr').find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest('tr').find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest('tr').find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POHaulUOMId + "'>" + POHaulUOMName + "</option>");
                            $(that).closest('tr').find('.listEquipCharges').val(POHaulUOMId);
                            $(that).closest('tr').find('.UOMforCustomerAndVendorId').val(POHaulUOMId);
                            $(that).closest('tr').find('.listEquipCharges').select2('enable', true);
                        }
                    }
                }

                $(that).closest('tr').find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest('tr').find('.MarkUpAmount').val(result.Data.Rate);


                //remove bind po item in list.
                haulPoList = haulPoList.filter(function (elem) {
                    return elem.value != POId + ',' + HaulId.toUpperCase();
                });

                $(that).closest('tr').find('#hdnHaulId').val(HaulId);
                $(that).closest('tr').find('#hdnPOId').val(POId);

                $(that).closest('tr').find('.itemId').val(HaulId);
                $(that).closest('tr').find('.PoId').val(POId);
                $(that).closest('tr').find('.IsAsset').val(isAsset);
            }

            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxable(that, JobClassType);

            ItemTotalEqupment(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SetHaulRate(that) {
    if ($(that).closest('tr').find('.IsMarkUp').is(":checked") || $(that).closest('tr').find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest('tr').find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var itemId;
    var purchaseOrderId;
    if ($(that).closest('tr').find("#HaulPOListIds") != undefined && $(that).closest('tr').find("#HaulPOListIds") == '') {
        itemId = $(that).closest('tr').find("#HaulPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest('tr').find("#HaulPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest('tr').find(".itemId").val();
        purchaseOrderId = $(that).closest('tr').find(".PoId").val();
    }
    var supId = $("#CustomerId").val();
    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".IsTaxApply").attr('checked', false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetHaulItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest('tr').find('.employeeRate').val(0.00);
                $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                $(that).closest('tr').find(".txtTaxAmount").val(0);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
            }
            JobClassTaxable(that, JobClassType);
            ItemTotalEqupment(that);
        },
        error: function (e) {
        }
    });
}

///////////////////         -- Material --        /////////////////////
materialPoList = [];
/*customermaterialUOMList = [];*/
function GetPOListMaterial() {
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    /*toastr.error("Please select Lease Location", "error");*/
    //    return;
    //}

    var _url = '/JobTicket/FillMaterialPurchaseOrderNo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, projectId: ProjectId },
        async: false,
        success: function (res) {
            if (res.Code == 200) {
                $.each(res.Data.ListOfMaterialPurchaseOrder, function (key, value) {
                    materialPoList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                });
                //$.each(res.Data.ListOfRateType, function (key, value) {
                //    customermaterialUOMList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                //});
            } else {
                /*toastr.error("Error while get AFE Number data", "error");*/
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        }
    });
}

function SetMaterialPoBlankItemToGrid() {
    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var supId = $("#SupervisorId").val();
    var isMobileView = window.innerWidth < 768;
    var branchId = $("#BranchLocationId").val();
    var subCusId = $("#SubCustomerId").val();
    var BillingTypeId = $("#BillingTypeId").val();
    var CustomerForemanId = $("#CustomerForemanId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }
    if (supId == undefined || supId == "") {
        toastr.info("Please select Supervisor", "Validation");
        return;
    }
    if (cusId == undefined || cusId == "") {
        toastr.info("Please select Customer", "Validation");
        return;
    }
    if (subCusId == undefined || subCusId == "") {
        toastr.info("Please select SubCustomer", "Validation");
        return;
    }
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        toastr.info("Please select Job Type", "Validation");
        return;
    }
    if (BillingTypeId == undefined || BillingTypeId == "") {
        toastr.info("Please select Billing Type", "Validation");
        return;
    }
    if (CustomerForemanId == undefined || CustomerForemanId == "") {
        toastr.info("Please select Customer Representative", "Validation");
        return;
    }
    var _url = '/JobTicket/AddBlankMaterialList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, jobTypeId: JobClassTypeId },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewMaterial').css('pointer-events', 'unset');
            $('#tblMaterial tbody').append(result);

            //$("#tblMaterial tr:last #MaterialPOListIds").empty();
            //$("#tblMaterial tr:last #MaterialPOListIds").append("<option value='' selected>-- Select --</option>");
            //$.each(materialPoList, function (key, value) {
            //    $("#tblMaterial tr:last #MaterialPOListIds").append("<option data-isasset=" + value.IsAsset + " value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            $('#tblMaterial tbody tr').each(function () {
                var value = $(this).find('#MaterialPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblMaterial tr:last #MaterialPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblMaterial tr:last #MaterialPOListIds").val('');

            //$("#tblMaterial tr:last .listEquipCharges").empty();
            //$("#tblMaterial tr:last .listEquipCharges").append("<option value='' selected>-- Select --</option>");
            //$.each(customermaterialUOMList, function (key, value) {
            //    $("#tblMaterial tr:last .listEquipCharges").append("<option value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            //$("#tblMaterial tr:last .listEquipCharges").val('');

            //$(".ddllistMaterial").select2();
            $(".listEquipCharges").select2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

var POMaterialUOMId;
var POMaterialUOMName;
function GetMaterialPOItemData(that) {
    $(that).closest('tr').find('.listEquipCharges').empty();
    $(that).closest('tr').find('.listEquipCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];

    var isAsset = false;
    if ($(that).closest('tr').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('tr').find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }
    var MaterialId = $(that).val().split(',')[1];

    var cusId = $("#CustomerId").val();

    var _url = '/JobTicket/GetMaterialPOItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { materialId: MaterialId, purchaseId: POId, projectId: ProjectId, custId: cusId, isAsset: isAsset, IsCheckInProject: IsCheckInProject },
        success: function (result) {
            if (result == "") {
                POMaterialUOMId = '';
                POMaterialUOMName = '';
                toastr.info("No data found.", "Info");
                return;
            }
            if (result.Data == undefined) {
                $(that).closest('tr').find('.qty').val(0);
                $(that).closest('tr').find('.employeeRate').val(0.00);
                $(that).closest('tr').find('#hdnMarkup').val('');

            }
            else {
                clearTRValue(that);

                if (result.Data.ListOfEquipmentChargesType.length > 0) {
                    for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                        $(that).closest('tr').find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
                    }
                }

                $(that).closest('tr').find('.qty').val(result.Data.Quantity);
                POMaterialUOMId = result.Data.UOMforCustomerAndVendorId;
                POMaterialUOMName = result.Data.UOMforCustomerAndVendorName;
                // Bill Type = Bid Or ChangeOrder
                if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
                    if (result.Data.IsRateFromMarkup == true) { // Project Rate = MarkUp
                        $(that).closest('tr').find('.IsMarkUp').attr("disabled", "disabled");
                        $(that).closest('tr').find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

                        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
                            $(that).closest('tr').find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POMaterialUOMId + "'>" + POMaterialUOMName + "</option>");
                            $(that).closest('tr').find('.listEquipCharges').val(POMaterialUOMId);
                            $(that).closest('tr').find('.UOMforCustomerAndVendorId').val(POMaterialUOMId);
                            $(that).closest('tr').find('.listEquipCharges').select2('enable', true);
                        }
                    }
                }

                $(that).closest('tr').find('#hdnMarkup').val(result.Data.Rate);
                $(that).closest('tr').find('.MarkUpAmount').val(result.Data.Rate);

                //remove bind po item in list.
                materialPoList = materialPoList.filter(function (elem) {
                    return elem.value != POId + ',' + MaterialId.toUpperCase();
                });

                $(that).closest('tr').find('#hdnMaterialId').val(MaterialId);
                $(that).closest('tr').find('#hdnPOId').val(POId);

                $(that).closest('tr').find('.itemId').val(MaterialId);
                $(that).closest('tr').find('.PoId').val(POId);
                $(that).closest('tr').find('.IsAsset').val(isAsset);
            }
            var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
            JobClassTaxable(that, JobClassType);

            ItemTotalEqupment(that);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function SetMaterialRates(that) {
    if ($(that).closest('tr').find('.IsMarkUp').is(":checked") || $(that).closest('tr').find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest('tr').find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest('tr').find("#MaterialPOListIds") != undefined && $(that).closest('tr').find("#MaterialPOListIds") == '') {
        itemId = $(that).closest('tr').find("#MaterialPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest('tr').find("#MaterialPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest('tr').find(".itemId").val();
        purchaseOrderId = $(that).closest('tr').find(".PoId").val();
    }
    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".IsTaxApply").attr('checked', false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }

    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetMaterialItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest('tr').find('.employeeRate').val(0.00);
                $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
                $(that).closest('tr').find(".txtTaxAmount").val(0);
            }
            JobClassTaxable(that, JobClassType);
            ItemTotalEqupment(that);
        },
        error: function (e) {
        }
    });
}

///////////////////         -- Service --        /////////////////////
servicePoList = [];
/*customerserviceUOMList = [];*/
function GetPOListService() {
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    if (cusId == undefined || cusId == "") {
        /*toastr.error("Please select Customer", "error");*/
        return;
    }
    //var leaseId = $("#LeaseLocationId").val();
    //if (leaseId == undefined || leaseId == "") {
    //    /*toastr.error("Please select Lease Location", "error");*/
    //    return;
    //}

    var _url = '/JobTicket/FillServicePurchaseOrderNo';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { custId: cusId, projectId: ProjectId },
        async: false,
        success: function (res) {
            if (res.Code == 200) {
                $.each(res.Data.ListOfServicePurchaseOrder, function (key, value) {
                    servicePoList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                });
                //$.each(res.Data.ListOfRateType, function (key, value) {
                //    customerserviceUOMList.push({ value: value.Value, Text: value.Text, IsAsset: value.IsAsset });
                //});
            } else {
                /*toastr.error("Error while get AFE Number data", "error");*/
            }
        },
        error: function () {
            /*toastr.error("Error while inserting data");*/
        },
        complete: function () {
            var selectedArr = [];
            $('.ServicesPOListIds').each(function () {
                var selectedval = $(this).val();
                if (selectedval) {
                    selectedArr.push(selectedval);
                }
            });
            $('.ServicesPOListIds').each(function () {
                const $select = $(this);
                $select.find('option').each(function () {
                    const optionVal = $(this).attr('value');
                    if (optionVal && selectedArr.includes(optionVal) && !$select.val()?.includes(optionVal)) {
                        $(this).remove();
                    }
                });
            });
        }
    });
}

function SetServicePoBlankItemToGrid() {

    var JobClassTypeId = $("#JobClassTypeId").val();
    var ProjectId = $('#ProjectId').val();
    var cusId = $("#CustomerId").val();
    var branId = $("#BranchLocationId").val();
    var afeNumber = $("#AFENumberString").val();
    var supId = $("#SupervisorId").val();
    var isMobileView = window.innerWidth < 768;
    var branchId = $("#BranchLocationId").val();
    var subCusId = $("#SubCustomerId").val();
    var BillingTypeId = $("#BillingTypeId").val();
    var CustomerForemanId = $("#CustomerForemanId").val();
    if (branchId == undefined || branchId == "") {
        toastr.info("Please select Branch Location", "Validation");
        return;
    }
    if (supId == undefined || supId == "") {
        toastr.info("Please select Supervisor", "Validation");
        return;
    }
    if (cusId == undefined || cusId == "") {
        toastr.info("Please select Customer", "Validation");
        return;
    }
    if (subCusId == undefined || subCusId == "") {
        toastr.info("Please select SubCustomer", "Validation");
        return;
    }
    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        toastr.info("Please select Job Type", "Validation");
        return;
    }
    if (BillingTypeId == undefined || BillingTypeId == "") {
        toastr.info("Please select Billing Type", "Validation");
        return;
    }
    if (CustomerForemanId == undefined || CustomerForemanId == "") {
        toastr.info("Please select Customer Representative", "Validation");
        return;
    }

    var index = parseInt($('#tblServices tr.data-item').last().attr('data-index'));
    index = index + 1;
    var _url = '/JobTicket/AddBlankServiceList';
    $.ajax({
        url: _url,
        data: { custId: cusId, branchId: branId, projectId: ProjectId, jobTypeId: JobClassTypeId, afeNumber: afeNumber, index: index },
        type: 'POST',
        beforeSend: function () {
            showLoader();  // Show loader before the request starts
        },
        success: function (result) {
            $('#btnAddNewService').css('pointer-events', 'unset');
            $('#tblServices tbody').append(result);
            initializeServiceSelect2('#tblServices');
            //initializeServiceSelect2();
            //initializeServiceSelect2('#tblServices, #mobileviewjtservice');
            //$("#tblServices tr:last .ServicesPOListIds").empty();
            //$("#tblServices tr:last .ServicesPOListIds").append("<option value='' selected>-- Select --</option>");
            //$.each(servicePoList, function (key, value) {
            //    $("#tblServices tr:last .ServicesPOListIds").append("<option data-isasset=" + value.IsAsset + " value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            $('#tblServices tbody tr').each(function () {
                var value = $(this).find('.ServicesPOListIds').val();
                var isLastRow = $(this).is(':last-child');
                if (!isLastRow)
                    if (value != undefined && value != '')
                        $("#tblServices tr:last .ServicesPOListIds").find('option[value="' + value + '"]').remove();
            });
            $("#tblServices tr:last .ServicesPOListIds").val('');
            /*PrepareSummary();*/
            //$("#tblServices tr:last .listEquipCharges").empty();
            //$("#tblServices tr:last .listEquipCharges").append("<option value='' selected>-- Select --</option>");
            //$.each(customerserviceUOMList, function (key, value) {
            //    $("#tblServices tr:last .listEquipCharges").append("<option value=" + value.value + " selected>" + value.Text + "</option>");
            //});
            //$("#tblServices tr:last .listEquipCharges").val('');

            //$(".ddllistService").select2();
            $(".listEquipCharges").select2();
            $(".item-class-dropdown").select2();
            const $lastRow = $('#tblServices tbody tr:last');
            $lastRow.attr('data-poid', '');
            $lastRow.attr('data-itemcodeid', '');
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
            hideLoader();  // Hide loader once the request completes
        }
    });
}

var POServiceUOMId;
var POServiceUOMName;

// Shared function to process service result data (for both cached and API responses)
function processServiceResult(result, that, $row, quantity, POId, ServicesId, isAsset) {
    // Reset loading state and clear existing options
    $row.find('.listEquipCharges').empty();
    $row.find('.listEquipCharges').append("<option value>-- Select --</option>");

    if (result == "") {
        POServiceUOMId = '';
        POServiceUOMName = '';
        toastr.info("No data found.", "Info");
        return;
    }

    if (result.Data == undefined) {
        POServiceUOMId = '';
        POServiceUOMName = '';
        $row.find('.qty').val(0);
        $row.find('.employeeRate').val(0.00);
        $row.find('#hdnMarkup').val('');
    } else {
        clearTRValue(that);

        if (result.Data.ListOfEquipmentChargesType.length > 0) {
            for (var i = 0; i < result.Data.ListOfEquipmentChargesType.length; i++) {
                $row.find('.listEquipCharges').append("<option value='" + result.Data.ListOfEquipmentChargesType[i].Value + "'>" + result.Data.ListOfEquipmentChargesType[i].Text + "</option>");
            }
        }

        //$row.find('.qty').val(result.Data.Quantity);
        $row.find('.qty').val(quantity);
        var max = result.Data.RequiredItemCount;
        $row.find('.qty-wrapper').attr('data-max', max);
        console.log("Resolved max:", max);
        console.log("qty-wrapper found in row:", $row.find('.qty-wrapper'));
        POServiceUOMId = result.Data.UOMforCustomerAndVendorId;
        POServiceUOMName = result.Data.UOMforCustomerAndVendorName;

        $row.find('.IsMarkUp').attr("disabled", "disabled");
        $row.find('.employeeRate').val(parseFloat(result.Data.Rate).toFixed(2));

        if (result.Data.UOMforCustomerAndVendorId != undefined && result.Data.UOMforCustomerAndVendorId != '') {
            if ($row.find(".listEquipCharges option[value='" + POServiceUOMId + "']").length === 0) {
                $row.find('.listEquipCharges').append("<option data-IsPoUOM='true' value='" + POServiceUOMId + "'>" + POServiceUOMName + "</option>");
            }
            $row.find('.listEquipCharges').val(POServiceUOMId);
            $row.find('.UOMforCustomerAndVendorId').val(POServiceUOMId);
            $row.find('.listEquipCharges').prop('disabled', false).trigger('change');
        }

        $row.find('#hdnMarkup').val(result.Data.Rate);
        $row.find('.MarkUpAmount').val(result.Data.Rate);

        servicePoList = servicePoList.filter(function (elem) {
            return elem.value != POId + ',' + ServicesId.toUpperCase();
        });

        $row.find('#hdnServicesId').val(ServicesId);
        $row.find('#hdnPOId').val(POId);
        $row.find('.itemId').val(ServicesId);
        $row.find('.PoId').val(POId);
        $row.find('.IsAsset').val(isAsset);
        $row.attr('data-poid', POId);
        $row.attr('data-itemcodeid', ServicesId);
    }

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxable(that, JobClassType);
    ItemTotalEqupment(that);

    // Auto-populate and validate service items
    autoPopulateServiceDefaults($row, result);

    // ✅ NEW: Item Class auto-population after service selection
    autoPopulateItemClass($row, result, that);
}

// Enhanced auto-population and validation for service items
function autoPopulateServiceDefaults($row, result) {
    if (!result || !result.Data) return;

    var data = result.Data;

    // Auto-set default quantity if not already set
    var currentQty = parseFloat($row.find('.qty').val()) || 0;
    if (currentQty === 0 && data.RequiredItemCount && data.RequiredItemCount > 0) {
        var suggestedQty = Math.min(data.RequiredItemCount, 1); // Default to 1 or max allowed
        $row.find('.qty').val(suggestedQty.toFixed(2));
        console.log(`Auto-populated quantity: ${suggestedQty} (max: ${data.RequiredItemCount})`);
    }

    // Add real-time quantity validation
    var $qtyInput = $row.find('.qty');
    $qtyInput.off('input.serviceValidation').on('input.serviceValidation', function() {
        validateServiceQuantity($(this), data.RequiredItemCount);
    });

    // Auto-select first UOM if none selected
    var $uomSelect = $row.find('.listEquipCharges');
    if ($uomSelect.val() === '' && $uomSelect.find('option').length > 1) {
        var firstValidOption = $uomSelect.find('option:not([value=""]):first');
        if (firstValidOption.length) {
            $uomSelect.val(firstValidOption.val()).trigger('change');
            console.log('Auto-selected first UOM option');
        }
    }

    // Add visual indicators for required fields
    addServiceValidationIndicators($row, data);
}

// Real-time quantity validation for service items
function validateServiceQuantity($input, maxAllowed) {
    var value = parseFloat($input.val()) || 0;
    var $wrapper = $input.closest('.qty-wrapper');
    var max = maxAllowed || parseInt($wrapper.attr('data-max')) || 999999;

    // Remove previous validation classes
    $input.removeClass('is-valid is-invalid');
    $wrapper.find('.validation-feedback').remove();

    if (value <= 0) {
        $input.addClass('is-invalid');
        $wrapper.append('<div class="invalid-feedback validation-feedback">Quantity must be greater than 0</div>');
        return false;
    } else if (value > max) {
        $input.addClass('is-invalid');
        $wrapper.append(`<div class="invalid-feedback validation-feedback">Quantity cannot exceed ${max} (max allowed for this item)</div>`);
        return false;
    } else {
        $input.addClass('is-valid');
        if (max < 999999) {
            $wrapper.append(`<div class="valid-feedback validation-feedback">${max - value} remaining</div>`);
        }
        return true;
    }
}

// Add visual validation indicators for service items
function addServiceValidationIndicators($row, data) {
    // Add required field indicators
    var $qtyInput = $row.find('.qty');
    var $uomSelect = $row.find('.listEquipCharges');

    // Add asterisk for required fields
    if (!$qtyInput.siblings('.required-indicator').length) {
        $qtyInput.after('<span class="required-indicator text-danger" style="margin-left: 5px;">*</span>');
    }

    if (!$uomSelect.siblings('.required-indicator').length) {
        $uomSelect.after('<span class="required-indicator text-danger" style="margin-left: 5px;">*</span>');
    }

    // Add info tooltip for max quantity
    if (data.RequiredItemCount && data.RequiredItemCount < 999999) {
        var $qtyWrapper = $row.find('.qty-wrapper');
        if (!$qtyWrapper.find('.qty-info').length) {
            $qtyWrapper.append(`
                <small class="text-muted qty-info" style="display: block; font-size: 0.8em;">
                    Max: ${data.RequiredItemCount}
                </small>
            `);
        }
    }
}

// Item Class Auto-Population Engine - triggers ONLY after service selection
function autoPopulateItemClass($row, result, serviceDropdown) {
    if (!result || !result.Data) return;

    var afeNumber = $("#AFENumber").val();
    var headerItemClassIds = $("#ItemClassIds").val() || []; // Array of selected header Item Classes

    // Get AFE metadata from pre-loaded data or result
    var afeMetadata = window.preloadedServiceData?.AFEMetadata;
    var enableServiceItems = afeMetadata?.EnableServiceItems || false;

    // Get service's Item Class information from pre-loaded data
    var selectedServiceValue = $(serviceDropdown).val();
    var serviceItemClassIds = [];

    // Extract service Item Class IDs from pre-loaded data
    if (window.preloadedServiceData && window.preloadedServiceData.AllServices) {
        var selectedService = window.preloadedServiceData.AllServices.find(s =>
            `${s.PurchaseOrderId || '00000000-0000-0000-0000-000000000000'},${s.ServiceId}` === selectedServiceValue
        );
        if (selectedService && selectedService.ItemClassIds) {
            serviceItemClassIds = Array.isArray(selectedService.ItemClassIds)
                ? selectedService.ItemClassIds
                : [selectedService.ItemClassIds];
        }
    }

    // Get Item Class dropdown for auto-population
    var $itemClassDropdown = $row.find('.item-class-dropdown');
    if (!$itemClassDropdown.length) return; // No Item Class dropdown found

    console.log(`Item Class Auto-Population:`, {
        afeNumber: afeNumber || 'None',
        enableServiceItems: enableServiceItems,
        headerItemClasses: headerItemClassIds,
        serviceItemClasses: serviceItemClassIds
    });

    // Apply AFE EnableServiceItems compatibility rules
    if (enableServiceItems) {
        applyAFEServiceItemsRules($itemClassDropdown, headerItemClassIds, serviceItemClassIds);
    } else {
        applyStandardCompatibilityRules($itemClassDropdown, headerItemClassIds, serviceItemClassIds);
    }
}

// AFE with EnableServiceItems = YES rules
function applyAFEServiceItemsRules($dropdown, headerClasses, serviceClasses) {
    if (headerClasses.length === 1) {
        // Header has ONE Item Class
        if (serviceClasses.length === 1) {
            // Service has ONE Item Class → Auto-populate the service item's class
            $dropdown.val(serviceClasses[0]).trigger('change');
            console.log(`✅ Auto-populated Item Class: ${serviceClasses[0]} (Service's single class)`);
        } else if (serviceClasses.length > 1 && serviceClasses.includes(headerClasses[0])) {
            // Service has MULTIPLE Item Classes (including header's) → Auto-populate header's class
            $dropdown.val(headerClasses[0]).trigger('change');
            console.log(`✅ Auto-populated Item Class: ${headerClasses[0]} (Header's class - matches service)`);
        } else if (serviceClasses.length > 0 && !serviceClasses.some(sc => headerClasses.includes(sc))) {
            // Service has different Item Class(es) → Show validation message, disable
            showItemClassValidationError($dropdown, `This service is not compatible with the selected Item Class (${getItemClassName(headerClasses[0])})`);
        }
    } else if (headerClasses.length > 1) {
        // Header has MULTIPLE Item Classes
        var matchingClasses = serviceClasses.filter(sc => headerClasses.includes(sc));

        if (matchingClasses.length === 1) {
            // Service has ONE matching class → Auto-populate the matching class
            $dropdown.val(matchingClasses[0]).trigger('change');
            console.log(`✅ Auto-populated Item Class: ${matchingClasses[0]} (Single matching class)`);
        } else if (serviceClasses.length === 1 && headerClasses.includes(serviceClasses[0])) {
            // Service has ONE class (matches any header class) → Auto-populate the item's single class
            $dropdown.val(serviceClasses[0]).trigger('change');
            console.log(`✅ Auto-populated Item Class: ${serviceClasses[0]} (Service's class matches header)`);
        } else if (matchingClasses.length > 1) {
            // Service has MULTIPLE matching classes → User must select manually
            showItemClassChoiceMessage($dropdown, matchingClasses, 'Please select from available Item Classes');
        } else if (matchingClasses.length === 0) {
            // Service has NO matching classes → Show validation message, disable
            showItemClassValidationError($dropdown, `This service is not compatible with any of the selected Item Classes`);
        }
    }
}

// Standard compatibility rules (EnableServiceItems = NO)
function applyStandardCompatibilityRules($dropdown, headerClasses, serviceClasses) {
    if (headerClasses.length > 0) {
        var matchingClasses = serviceClasses.filter(sc => headerClasses.includes(sc));

        if (matchingClasses.length === 1) {
            // Single matching class → Auto-populate
            $dropdown.val(matchingClasses[0]).trigger('change');
            console.log(`✅ Auto-populated Item Class: ${matchingClasses[0]} (Standard compatibility)`);
        } else if (matchingClasses.length > 1) {
            // Multiple matches → User selects
            showItemClassChoiceMessage($dropdown, matchingClasses, 'Multiple compatible classes available');
        } else {
            // No matches → Disable with explanation
            showItemClassValidationError($dropdown, `This service does not match the selected Item Classes`);
        }
    }
}

// Helper functions for Item Class validation UI
function showItemClassValidationError($dropdown, message) {
    $dropdown.prop('disabled', true);
    $dropdown.val('').trigger('change');
    $dropdown.after(`<div class="item-class-error text-danger small">${message}</div>`);
    console.log(`❌ Item Class validation error: ${message}`);
}

function showItemClassChoiceMessage($dropdown, availableClasses, message) {
    // Filter dropdown to only show available classes
    $dropdown.find('option').each(function() {
        var optionValue = $(this).val();
        if (optionValue && !availableClasses.includes(optionValue)) {
            $(this).prop('disabled', true).addClass('text-muted');
        }
    });

    $dropdown.after(`<div class="item-class-info text-info small">${message}</div>`);
    console.log(`ℹ️ Item Class choice required: ${message}`, availableClasses);
}

function getItemClassName(itemClassId) {
    // Helper to get readable Item Class name from ID
    var $option = $("#ItemClassIds option[value='" + itemClassId + "']");
    return $option.length ? $option.text() : `Class ${itemClassId}`;
}

// Global service validation before form submission
function validateAllServiceItems() {
    var isValid = true;
    var errors = [];

    $('.data-item[data-category="Service"]').each(function() {
        var $row = $(this);
        var serviceId = $row.find('.itemId').val();

        // Skip empty rows
        if (!serviceId || serviceId === '00000000-0000-0000-0000-000000000000') {
            return true; // Continue to next iteration
        }

        var serviceName = $row.find('select[name*="ServicesPOListIds"] option:selected').text() || 'Unknown Service';
        var quantity = parseFloat($row.find('.qty').val()) || 0;
        var uom = $row.find('.listEquipCharges').val();
        var rate = parseFloat($row.find('.employeeRate').val()) || 0;
        var maxAllowed = parseInt($row.find('.qty-wrapper').attr('data-max')) || 999999;

        // Validate quantity
        if (quantity <= 0) {
            errors.push(`${serviceName}: Quantity must be greater than 0`);
            isValid = false;
        } else if (quantity > maxAllowed && maxAllowed < 999999) {
            errors.push(`${serviceName}: Quantity (${quantity}) exceeds maximum allowed (${maxAllowed})`);
            isValid = false;
        }

        // Validate UOM selection
        if (!uom || uom === '') {
            errors.push(`${serviceName}: Please select a Unit of Measure`);
            isValid = false;
        }

        // Validate rate (for Admin users)
        var userRoles = window.UserSession?.UserRoles || [];
        if ((userRoles.includes('Admin') || userRoles.includes('Super Admin')) && rate <= 0) {
            errors.push(`${serviceName}: Rate must be greater than 0`);
            isValid = false;
        }

        // Visual validation feedback
        if (quantity <= 0 || quantity > maxAllowed) {
            $row.find('.qty').addClass('is-invalid').removeClass('is-valid');
        } else {
            $row.find('.qty').addClass('is-valid').removeClass('is-invalid');
        }

        if (!uom) {
            $row.find('.listEquipCharges').addClass('is-invalid').removeClass('is-valid');
        } else {
            $row.find('.listEquipCharges').addClass('is-valid').removeClass('is-invalid');
        }
    });

    // Display validation errors
    if (!isValid && errors.length > 0) {
        var errorMessage = 'Please fix the following service item errors:\n\n' + errors.join('\n');
        toastr.error(errorMessage, 'Service Validation Failed');

        // Scroll to first invalid service item
        var $firstInvalid = $('.data-item[data-category="Service"] .is-invalid').first();
        if ($firstInvalid.length) {
            $firstInvalid.focus();
            $('html, body').animate({
                scrollTop: $firstInvalid.offset().top - 100
            }, 500);
        }
    }

    return isValid;
}

// Enhanced service cache invalidation on AFE/Customer changes
function invalidateServiceCacheOnChange() {
    var currentCustomerId = $("#CustomerId").val();
    var currentAFE = $("#AFENumber").val();

    // Invalidate service-related cache when critical parameters change
    if (window.jobTicketCache) {
        var servicePattern = `service_item_`;
        var customerPattern = `customer_${currentCustomerId}`;
        var afePattern = `afe_${currentAFE}`;

        jobTicketCache.invalidate(servicePattern);
        console.log('Service cache invalidated due to parameter changes');
    }
}

function GetServicePOItemData(that) {
    //var $row = $(that).closest('tr').length > 0 ? $(that).closest('tr') : $(that).closest('.container-fluid');
    var $row = $(that).closest('.data-item');
    var ItemCategories = $("#ItemClassIds").val();
    var afeNumber = $("#AFENumber").val();

    $row.find('.listEquipCharges').empty();
    $row.find('.listEquipCharges').append("<option value>-- Select --</option>");

    var BillType = $('#BillingTypeId').find(":selected").text();
    var ProjectId = $("#ProjectId").val();

    var IsCheckInProject = false;

    if (BillType != undefined && (BillType.toLowerCase() == "bid" || BillType.toLowerCase() == "changeorder")) {
        IsCheckInProject = true;
    }

    var POId = $(that).val().split(',')[0];

    var isAsset = false;
    if ($(that).find('option:selected').attr("data-isasset") == 'true' || $(that).find('option:selected').attr("data-isasset") == 'True') {
        isAsset = true;
    }

    var ServicesId = $(that).val().split(',')[1];
    var cusId = $("#CustomerId").val();
    var subCustomerId = $("#SubCustomerId").val();
    var jobticketId = $("#JobTicketId").val();
    var quantity = $row.find('.qty').val();
    var _url = '/JobTicket/GetServicePOItemDetails';

    // Create cache key for service item data
    var cacheKey = `service_item_${ServicesId}_${POId}_${cusId}_${subCustomerId || 0}_${afeNumber || 'null'}_${isAsset}_${IsCheckInProject}_${ProjectId || 'null'}`;

    // Check cache first
    var cachedResult = jobTicketCache.get(cacheKey);
    if (cachedResult) {
        console.log(`Service cache hit: ${cacheKey}`);
        processServiceResult(cachedResult, that, $row, quantity, POId, ServicesId, isAsset);
        return;
    }

    // Show loading indicator
    var loadingHtml = '<option value="" disabled selected><i class="fa fa-spinner fa-spin"></i> Loading...</option>';
    $row.find('.listEquipCharges').empty().append(loadingHtml);
    $(that).prop('disabled', true);

    $.ajax({
        url: _url,
        type: 'POST',
        data: { jobticketId: jobticketId, serviceId: ServicesId, purchaseId: POId, projectId: ProjectId, custId: cusId, subCustomerId: subCustomerId, isAsset: isAsset, IsCheckInProject: IsCheckInProject, afeNumber: afeNumber },
        success: function (result) {
            // Cache successful results (15-minute TTL)
            if (result && result !== "") {
                jobTicketCache.set(cacheKey, result, 900000); // 15 minutes
                console.log(`Service cached: ${cacheKey}`);
            }

            // Process result using shared function
            processServiceResult(result, that, $row, quantity, POId, ServicesId, isAsset);
        },
        error: function (jqXHR, textStatus, errorThrown) {
            console.error("Error in GetServicePOItemData:", jqXHR, textStatus, errorThrown);

            // Reset loading state and show error
            $row.find('.listEquipCharges').empty().append("<option value>-- Select --</option>");
            $(that).prop('disabled', false);

            // Show user-friendly error message
            var errorMsg = "Failed to load service details. ";
            if (jqXHR.status === 401) {
                errorMsg += "Please log in again.";
            } else if (jqXHR.status === 403) {
                errorMsg += "Access denied.";
            } else if (jqXHR.status >= 500) {
                errorMsg += "Server error. Please try again.";
            } else if (textStatus === 'timeout') {
                errorMsg += "Request timed out. Please try again.";
            } else {
                errorMsg += "Please check your connection and try again.";
            }

            toastr.error(errorMsg, "Service Load Error");
        },
        complete: function (jqXHR, status) {
            // Always re-enable the dropdown after request completes
            $(that).prop('disabled', false);
            var selectedArr = [];
            $('.ServicesPOListIds').each(function () {
                var selectedval = $(this).val();
                if (selectedval) {
                    selectedArr.push(selectedval);
                }
            });
            $('.ServicesPOListIds').each(function () {
                const $select = $(this);
                $select.find('option').each(function () {
                    const optionVal = $(this).attr('value');
                    if (optionVal && selectedArr.includes(optionVal) && !$select.val()?.includes(optionVal)) {
                        $(this).remove();
                    }
                });
            });
        }
    });
}

function SetServiceRate(that) {
    if ($(that).closest('tr').find('.IsMarkUp').is(":checked") || $(that).closest('tr').find('.IsMarkUp').is(":disabled")) {
        return;
    }

    if ($(that).val() == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    var JobClassTypeId = $("#JobClassTypeId").val();
    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");

    if (JobClassTypeId == undefined || JobClassTypeId == "") {
        $("#divLoading").hide();
        toastr.error("Please select Job Type", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var BranchLocationId = $("#BranchLocationId").val();
    if ($("#CustomerSalesTaxName").val() == 'Branch Location (Pull tax from tax master)' && (BranchLocationId == undefined || BranchLocationId == "")) {
        $("#divLoading").hide();
        toastr.error("Please select Branch Locations", "Error");
        $(that).closest('tr').find('.listEquipCharges').val(null).select2();
        return;
    }
    var Quantity = $(that).closest('tr').find(".qty").val();
    var LeaseLocationId = $("#LeaseLocationId").val();
    var rateTypeId = $(that).val();
    var supId = $("#CustomerId").val();

    var itemId;
    var purchaseOrderId;
    if ($(that).closest('tr').find(".ServicesPOListIds") != undefined && $(that).closest('tr').find(".ServicesPOListIds") == '') {
        itemId = $(that).closest('tr').find(".ServicesPOListIds").val().split(',')[1];
        purchaseOrderId = $(that).closest('tr').find(".ServicesPOListIds").val().split(',')[0];
    }
    else {
        itemId = $(that).closest('tr').find(".itemId").val();
        purchaseOrderId = $(that).closest('tr').find(".PoId").val();
    }

    if (supId == "" || itemId == "" || rateTypeId == "") {
        $(that).closest('tr').find('.employeeRate').val(0.00);
        $(that).closest('tr').find(".IsTaxApply").attr('checked', false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
        return;
    }
    $.ajax({
        type: "GET",
        data: { customerId: supId, itemCodeId: itemId, rateId: rateTypeId, qty: Quantity, jobClassTypeId: JobClassTypeId, leaseLocationId: LeaseLocationId, branchLocationId: BranchLocationId, purchaseOrderId: purchaseOrderId },
        url: '/JobTicket/GetServiceItemCodeRates',
        success: function (res) {
            if (res != null && res != undefined && res.Code == 200) {
                $(that).closest('tr').find('.employeeRate').val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find("input[name$='.Rate']").val(parseFloat(res.data.Rate).toFixed(2));
                $(that).closest('tr').find(".itemId").val(itemId);
                if (res.data.IsTaxApply == true) {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", true);
                } else {
                    $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                }
                $(that).closest('tr').find(".lblTaxAmount").text("$" + res.data.TaxAmount);
                $(that).closest('tr').find(".txtTaxAmount").val(res.data.TaxAmount);
                $(that).closest('tr').find(".UOMType").val(res.data.UOMType);
            }
            else {
                //toastr.info(res.Message, "Validation")
                $(that).closest('tr').find('.employeeRate').val(0.00);
                $(that).closest('tr').find(".IsTaxApply").prop("checked", false);
                $(that).closest('tr').find(".txtTaxAmount").val(0);
                $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
            }
            JobClassTaxable(that, JobClassType);
            ItemTotalEqupment(that);
        },
        error: function (e) {
        }
    });
}

///////////////////// Job Type Common Function ////////////////////////////
function JobClassTaxable(that, JobClassType) {
    if (JobClassType.toLowerCase() == "no") {
        $(that).closest('tr').find('.IsTaxApply').attr("disabled", "disabled");
        $(that).closest('tr').find('.IsTaxApply').attr("checked", false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0);
        $(that).closest('tr').find(".txtTaxAmount").val(0);
    }
}

////////////////////   Remove PO //////////////////////////
deletedItems = [];
function RemovePoItemRow(that, id) {
    //var poId = $(that).closest('tr').find('.PoId').val();

    //if ($(that).closest('tr').find('option:selected').attr("data-isasset") == 'true' || $(that).closest('tr').find('option:selected').attr("data-isasset") == 'True') {
    //    $(that).closest('tr').remove();
    //    return;
    //}

    //if (poId == '00000000-0000-0000-0000-000000000000') {
    //    $(that).closest('tr').remove();
    //    return;
    //}

    if (id != undefined) {
        if (id == 'EquipmentsPOListIds') {
            var itemId = $(that).closest('tr').find(".itemId").val();
            var purchaseId = $(that).closest('tr').find("#hdnPOId").val();
            var quantity = $(that).closest('tr').find(".usedQty").val();

            var ponID = $(that).closest('tr').find('.EquipmentsPOListIds').val();
            var poName = $(that).closest('tr').find('.EquipmentsPOListIds option:selected').text();
            var isasset = $(that).closest('tr').find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest('tr').find('#hdnPOId').val() + ',' + $(that).closest('tr').find('#hdnEquipmentId').val();
                poName = $(that).closest('tr').find('td').eq(0).text();
                isasset = $(that).closest('tr').find('.IsAsset').val().toLowerCase();
            }
            equipmentPoList = equipmentPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            equipmentPoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest('tr').find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Equipment', qty: quantity });
        }
        else if (id == 'FleetPOListIds') {
            var itemId = $(that).closest('tr').find(".itemId").val();
            var purchaseId = $(that).closest('tr').find("#hdnPOId").val();
            var quantity = $(that).closest('tr').find(".usedQty").val();
            var ponID = $(that).closest('tr').find('#FleetPOListIds').val();
            var poName = $(that).closest('tr').find('#FleetPOListIds option:selected').text();
            var isasset = $(that).closest('tr').find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest('tr').find('#hdnPOId').val() + ',' + $(that).closest('tr').find('#hdnFleetId').val();
                poName = $(that).closest('tr').find('td').eq(0).text();
                isasset = $(that).closest('tr').find('.IsAsset').val().toLowerCase();
            }
            fleetPoList = fleetPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            fleetPoList.push({ value: ponID, Text: poName, IsAsset: isasset });
            var detailid = $(that).closest('tr').find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Fleet', qty: quantity });
        }
        else if (id == 'HaulPOListIds') {
            var itemId = $(that).closest('tr').find(".itemId").val();
            var purchaseId = $(that).closest('tr').find("#hdnPOId").val();
            var quantity = $(that).closest('tr').find(".usedQty").val();
            var ponID = $(that).closest('tr').find('#HaulPOListIds').val();
            var poName = $(that).closest('tr').find('#HaulPOListIds option:selected').text();
            var isasset = $(that).closest('tr').find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest('tr').find('#hdnPOId').val() + ',' + $(that).closest('tr').find('#hdnHaulId').val();
                poName = $(that).closest('tr').find('td').eq(0).text();
                isasset = $(that).closest('tr').find('.IsAsset').val().toLowerCase();
            }
            haulPoList = haulPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            haulPoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest('tr').find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Haul', qty: quantity });
        }
        else if (id == 'ServicesPOListIds') {
            var $row = $(that).closest('tr');
            var itemId = $row.find(".itemId").val();
            var purchaseId = $row.find("#hdnPOId").val();
            var quantity = $row.find(".usedQty").val();
            var ponID = $row.find('.ServicesPOListIds').val();
            var poName = $row.find('.ServicesPOListIds option:selected').text();
            var isasset = $row.find('option:selected').attr("data-isasset");

            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $row.find('#hdnPOId').val() + ',' + $row.find('#hdnServicesId').val();
                poName = $row.find('td').eq(0).text();
                isasset = $row.find('.IsAsset').val().toLowerCase();
            }

            servicePoList = servicePoList.filter(function (elem) {
                return elem.value != ponID;
            });
            servicePoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $row.find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Service', qty: quantity });

            var index = $row.attr('data-index');
            if (serviceFiles[index] != null)
                serviceFiles[index] = [];
            $row.remove();
            $(`#tblServices`)
                .find(`.image-row[data-index="${index}"]`)
                .remove();
            return;
        }
        else if (id == 'MaterialPOListIds') {
            var itemId = $(that).closest('tr').find(".itemId").val();
            var purchaseId = $(that).closest('tr').find("#hdnPOId").val();
            var quantity = $(that).closest('tr').find(".usedQty").val();
            var ponID = $(that).closest('tr').find('#MaterialPOListIds').val();
            var poName = $(that).closest('tr').find('#MaterialPOListIds option:selected').text();
            var isasset = $(that).closest('tr').find('option:selected').attr("data-isasset");
            if (ponID == undefined && poName == "" && isasset == undefined) {
                ponID = $(that).closest('tr').find('#hdnPOId').val() + ',' + $(that).closest('tr').find('#hdnMaterialId').val();
                poName = $(that).closest('tr').find('td').eq(0).text();
                isasset = $(that).closest('tr').find('.IsAsset').val().toLowerCase();
            }
            materialPoList = materialPoList.filter(function (elem) {
                return elem.value != ponID;
            });
            materialPoList.push({ value: ponID, Text: poName, IsAsset: isasset });

            var detailid = $(that).closest('tr').find(".jobticketDetailId").val();
            if (detailid != undefined && detailid > 0)
                deletedItems.push({ poId: purchaseId, itemId: itemId, type: 'Material', qty: quantity });
        }
    }

    $(that).closest('tr').remove();

    //var _url = '/JobTicket/GetPONameById';
    //$.ajax({
    //    url: _url,
    //    type: 'POST',
    //    dataType: 'json',
    //    data: { poId: poId },
    //    success: function (res) {

    //    },
    //    error: function () {
    //        /*toastr.error("Error while inserting data");*/
    //    }
    //});
}

function ItemTotal(that) {
    // IsTax Apply Calculation
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {

        var Hours = $(that).closest('tr').find(".fleetHours").val();
        var Rate = $(that).closest('tr').find(".fleetRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest('tr').find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest('tr').find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest('tr').find(".fleetHours").val()) * parseFloat($(that).closest('tr').find(".fleetRate").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest('tr').find(".fleetHours").val()) * parseFloat($(that).closest('tr').find(".fleetRate").val());
    }
    $(that).closest('tr').find(".ttlItem").val(ttl.toFixed(2))
}

function ItemTotalEqupment(that) {
    // IsTax Apply Calculation
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {

        var Hours = $(that).closest('tr').find(".qty").val();
        var Rate = $(that).closest('tr').find(".employeeRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest('tr').find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest('tr').find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest('tr').find(".employeeRate").val()) * parseFloat($(that).closest('tr').find(".qty").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest('tr').find(".employeeRate").val()) * parseFloat($(that).closest('tr').find(".qty").val());
    }
    $(that).closest('tr').find(".ttlItem").val(ttl.toFixed(2))
}

function ItemTotalEmployee(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // IsTax Apply Calculation
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
        $(that).closest('tr').find(".IsTaxApply").val(true);
        var Hours = $(that).closest('tr').find(".empHours").val();
        var Rate = $(that).closest('tr').find(".employeeRate").val();
        var taxApply = 0;
        var totalAmount = parseFloat(Hours) * parseFloat(Rate);

        if (ApplicableTax > 0)
            taxApply = (totalAmount * ApplicableTax) / 100;
        else
            taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

        $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(3));
        $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(3));
    } else {
        $(that).closest('tr').find(".IsTaxApply").val(false);
        $(that).closest('tr').find(".lblTaxAmount").text("$" + 0.000);
        $(that).closest('tr').find(".txtTaxAmount").val(0.000);
    }

    var itemTax = 0;
    var ttl = 0;
    if ($(that).closest('tr').find(".IsTaxApply").is(":checked")) {
        itemTax = parseFloat($(that).closest('tr').find(".txtTaxAmount").val());
    }
    if (itemTax > 0) {
        var ttlRate = parseFloat($(that).closest('tr').find(".employeeRate").val()) * parseFloat($(that).closest('tr').find(".empHours").val());
        ttl = ttlRate + itemTax;
    }
    else {
        ttl = parseFloat($(that).closest('tr').find(".employeeRate").val()) * parseFloat($(that).closest('tr').find(".empHours").val());
    }
    $(that).closest('tr').find(".ttlItem").val(ttl.toFixed(2))
}

///////////////////////////////// Tax Calculation ////////////////////////////////
function CalculationTaxForFleet(that, isPlaces = false) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest('tr').find('.UOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.fleetHours').val());
        $(that).closest('tr').find('.fleetHours').val(fqty);
    }

    // Check Enter Value is PO Same or Not
    var Poid = $(that).closest('tr').find(".PoId").val();
    var jobticketDetailId = $(that).closest('tr').find(".jobticketDetailId").val();
    var Hours = $(that).closest('tr').find(".fleetHours").val();
    var ItemId = $(that).closest('tr').find(".itemId").val();

    var IsAsset = $(that).closest('tr').find(".IsAsset").val();
    if (IsAsset.toLowerCase() == "false") {
        var _url = '/JobTicket/MatchPOReceiveQuantity';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { itemId: ItemId, poId: Poid, type: 2, detailId: jobticketDetailId },
            async: false,
            success: function (res) {
                if (res.Code == 200) {
                    //if (parseFloat(Hours) > parseFloat(res.Data.Data)) {
                    //    toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                    //    $(that).closest('tr').find('.fleetHours').val(parseFloat(res.Data.Data));
                    //}
                    var type = 'Fleet';
                    var jtUsedQty = getSumOfQty(Poid, ItemId, type);
                    jtUsedQty = isNaN(jtUsedQty) ? 0 : jtUsedQty;
                    res.Data.TotalQty = parseFloat(res.Data.TotalQty) + parseFloat(jtUsedQty);
                    res.Data.POQty = parseFloat(res.Data.POQty) + parseFloat(jtUsedQty);
                    if (res.Data.RecurringType == 2) {
                        if (parseFloat(Hours) > parseFloat(res.Data.TotalQty)) {
                            toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                            $(that).closest('tr').find('.qty').val(parseFloat(res.Data.TotalQty).toFixed(2));
                            $(that).closest('tr').find('.fleetHours').val(parseFloat(res.Data.TotalQty).toFixed(2));
                        }
                    }
                    else if (parseFloat(Hours) > parseFloat(res.Data.POQty)) {
                        toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                        $(that).closest('tr').find('.qty').val(parseFloat(res.Data.POQty).toFixed(2));
                        $(that).closest('tr').find('.fleetHours').val(parseFloat(res.Data.POQty).toFixed(2));
                    }
                } else {
                    $(that).closest('tr').find('.fleetHours').val(0);
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data");*/
            }
        });
    }

    var Rate = $(that).closest('tr').find(".fleetRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;

    $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxable(that, JobClassType);

    ItemTotal(that);
}

function CalculationTaxesPOS(that, isPlaces = false, typE) {
    if (isPlaces == true) {
        //Set 2 places in decimals
        var currentObj = $(that);
        var currentVal = currentObj.val();
        if (!isNaN(currentVal)) {
            var updatedVal = parseFloat(currentVal).toFixed(2);
            currentObj.val(updatedVal);
        }
        else {
            currentObj.val("");
        }
    }
    // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
    if ($(that).closest('tr').find('.UOMType').val().toLowerCase() == 'count') {
        var fqty = Math.trunc($(that).closest('tr').find('.qty').val());
        $(that).closest('tr').find('.qty').val(fqty);
    }

    // Check Enter Value is PO Same or Not
    var Poid = $(that).closest('tr').find(".PoId").val();
    var jobticketDetailId = $(that).closest('tr').find(".jobticketDetailId").val();
    var Hours = $(that).closest('tr').find(".qty").val();
    var ItemId = $(that).closest('tr').find(".itemId").val();

    var IsAsset = $(that).closest('tr').find(".IsAsset").val();
    var uomTypeId = $(that).closest('tr').find('.listEquipCharges').val()
    if (IsAsset.toLowerCase() == "false") {
        var _url = '/JobTicket/MatchPOReceiveQuantity';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { itemId: ItemId, poId: Poid, type: typE, detailId: jobticketDetailId, uomTypeId: uomTypeId },
            async: false,
            success: function (res) {
                if (res.Code == 200) {
                    var type = typE == 2 ? 'Fleet' : typE == 3 ? 'Equipment' : typE == 4 ? 'Haul' : typE == 5 ? 'Service' : typE == 2 ? 'Material' : 'Fleet';
                    var jtUsedQty = getSumOfQty(Poid, ItemId, type);
                    jtUsedQty = isNaN(jtUsedQty) ? 0 : jtUsedQty;
                    res.Data.TotalQty = parseFloat(res.Data.TotalQty) + parseFloat(jtUsedQty);
                    res.Data.POQty = parseFloat(res.Data.POQty) + parseFloat(jtUsedQty);
                    //if (parseFloat(Hours) > parseFloat(res.Data.Data)) {
                    //    toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                    //    $(that).closest('tr').find('.qty').val(parseFloat(res.Data.Data).toFixed(2));
                    //}
                    if (res.Data.MeasureTypeName != "Time") {
                        if (res.Data.RecurringType == 2) {
                            if (parseFloat(Hours) > parseFloat(res.Data.TotalQty)) {
                                toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                                $(that).closest('tr').find('.qty').val(parseFloat(res.Data.POQty).toFixed(2));
                            }
                        }
                        else if (parseFloat(Hours) > parseFloat(res.Data.POQty)) {
                            toastr.error("Quantity can not be more than the received quantity in PO.", "Error");
                            $(that).closest('tr').find('.qty').val(parseFloat(res.Data.POQty).toFixed(2));
                        }
                    }
                } else {
                    $(that).closest('tr').find('.qty').val(0);
                }
            },
            error: function () {
                /*toastr.error("Error while inserting data");*/
            }
        });
    }

    var Rate = $(that).closest('tr').find(".employeeRate").val();
    var taxApply = 0;
    var totalAmount = parseFloat(Hours) * parseFloat(Rate);

    if (ApplicableTax > 0)
        taxApply = (totalAmount * ApplicableTax) / 100;
    else
        taxApply = (totalAmount * parseFloat($("#TaxPercentage").val())) / 100;
    $(that).closest('tr').find(".lblTaxAmount").text("$" + taxApply.toFixed(2));
    $(that).closest('tr').find(".txtTaxAmount").val(taxApply.toFixed(2));

    var JobClassType = $('#JobClassTypeId option:selected').attr("data-tax");
    JobClassTaxable(that, JobClassType);

    ItemTotalEqupment(that);
}

function getSumOfQty(poId, itemId, type) {
    let sumQty = 0;

    $.each(deletedItems, function (index, item) {
        if (item.poId === poId && item.itemId === itemId && item.type === type) {
            sumQty += item.qty;
        }
    });

    return sumQty;
}

function AddJobTicketComment(id) {
    var jobTicketId = id;
    $("#AddJobTicketComment").modal('show');
    $("#AddJobTicketComment .modal-body #JobTicketId").val(jobTicketId);
}

function GetJobTicketCommentDetail(Id, jobTicketNo) {
    var _url = '/JobTicket/GetCommentDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, jobTicketNo: jobTicketNo },
        success: function (result) {
            $("#JobTicketCommentDetail").modal('show');
            $("#JobTicketCommentDetail #hdnJobTicketId").val(Id);
            $("#JobTicketCommentDetail .modal-title").html("Job Ticket Comments");
            $("#JobTicketCommentDetail .modal-body").html(result);

            $("#btnAddJTCmnt").off("click").on("click", function (e) {
                e.preventDefault();

                $("#AddJobTicketComment .modal-body #txtComment").val('');
                var jobTicketId = $("#JobTicketCommentDetail #hdnJobTicketId").val();
                $("#AddJobTicketComment").modal('show');
                $("#AddJobTicketComment .modal-body #JobTicketId").val(jobTicketId);
            });

            $(document).off("click", "#saveComment").on("click", "#saveComment", function (e) {
                e.preventDefault();

                AddJobTicketCommentValidation();

                var form = $("#formAddJobTicketComment");

                if (!form.valid()) return;

                form.ajaxSubmit({
                    dataType: 'json',
                    success: function (res) {
                        if (res && res.Code === 200) {
                            toastr.success(res.Message || "Comment saved successfully.", "Success");

                            $("#AddJobTicketComment .modal-body #txtComment").val('');
                            $("#AddJobTicketComment").modal('hide');

                            const jobTicketId = $("#AddJobTicketComment .modal-body #JobTicketId").val();
                            const jobTicketNo = $("#JobTicketCommentDetail .modal-title").text().split(":")[1]?.trim() || "";
                            GetJobTicketCommentDetail(jobTicketId, jobTicketNo);
                        } else {
                            toastr.error(res.Message || "Failed to save comment.", "Error");
                        }
                    },
                    error: function () {
                        toastr.error("Server error while saving comment.", "Error");
                    }
                });
            });

        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}


function ShowFullComment(comment) {
    $("#ShowFullComment").modal('show');
    $("#ShowFullComment .modal-body #txtComment").html(comment);
}


$(document).on("click", "#btnAddJTCmnt", function (e) {
    e.preventDefault();

    $("#AddJobTicketComment .modal-body #txtComment").text('');
    var jobTicketId = $("#JobTicketCommentDetail #hdnJobTicketId").val();
    $("#AddJobTicketComment").modal('show');
    $("#AddJobTicketComment .modal-body #JobTicketId").val(jobTicketId);
});

function AddJobTicketCommentValidation() {
    $("#formAddJobTicketComment").validate({
        rules: {
            Comment: { required: true }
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



//function gridLoadHideColumnApproved() {
//    var _url = '/JobTicket/GridSaveColumnApproved';
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != null) {
//                response.Data.forEach(function (item) {
//                    var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
//                    if (grid != undefined) {
//                        var ColumnName = item.ColumnName;
//                        if (item.IsVisible) {
//                            grid.showColumn(ColumnName);
//                        } else {
//                            grid.hideColumn(ColumnName);
//                        }
//                    }
//                });

//                var newOrder = response.Data;
//                var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");

//                for (var i = 0; i < newOrder.length; i++) {
//                    var field = newOrder[i];
//                    if (grid != undefined) {
//                        $(grid.columns).each(function () {
//                            if (this.field === field.ColumnName) {
//                                grid.reorderColumn(i, this);
//                            }
//                        });
//                    }
//                }

//            }
//        },
//        error: function () {
//        }
//    });
//}
function gridLoadHideColumnApproved() {
    var _url = '/JobTicket/GridLoadHideColumnApproved';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
                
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
                            //grid.reorderColumn(newIndex, grid.columns.find(c => c.field === columnName));

                            // Find the column by field name
                            var column = grid.columns.find(c => c.field === columnName);

                            // Only reorder if the column exists
                            //if (column) {
                            //    var newIndex = index < selectionColumnIndex ? index : index + 1;
                            //    grid.reorderColumn(newIndex, column);
                            //} 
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

function gridSaveColumnApproved() {

    var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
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
        var _url = '/JobTicket/GridSaveColumnApproved';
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
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
$("#columname").selectpicker({
    liveSearch: true
});

$("#columnameApproved").selectpicker({
    liveSearch: true
});


function ReadyToInvoiceJobTicketNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJobTicketNoFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function updateJobTicketGridTotal(jobTicketId, grandTotal) {
    // Find the Kendo Grid
    var grid = $("#JobTicketGrid").data("kendoGrid");
    if (grid) {
        // Find the row by JobTicketId
        var row = grid.tbody.find("tr").filter(function () {
            return grid.dataItem(this).JobTicketId === jobTicketId;
        });

        if (row.length > 0) {
            // Get the data item
            var dataItem = grid.dataItem(row);
            if (dataItem) {
                // Override the InvoiceTotal with GrandTotal
                dataItem.set("InvoiceTotal", grandTotal);

                // Refresh the row to update UI
                grid.refresh();
            }
        }
    }
}

function ReadyToInvoiceJobTicketCustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJobTicketCustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ReadyToInvoiceJTOrderByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJTOrderByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ReadyToInvoiceJobTicketSupervisorFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJobTicketSupervisorFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ReadyToInvoiceJobTicketLeaseLocFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJobTicketLeaseLocFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ReadyToInvoiceJTAFEFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJTAFEFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ReadyToInvoiceJobTicketBillTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJobTicketBillTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ReadyToInvoiceJobTicketClassTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/ReadyToInvoiceJobTicketClassTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function ExportJobTickets() {
    var grid = $("#JobTicketGrid").data("kendoGrid");

    // Store the initial hidden state of each column
    var hiddenColumns = [];

    //Unhide all hidden columns before export
    grid.columns.forEach(function (column, index) {
        if (column.hidden) {
            hiddenColumns.push(index);
            grid.showColumn(index);
        }
    });

    grid.saveAsExcel();

    // Restore the hidden state of the columns after export
    hiddenColumns.forEach(function (index) {
        grid.hideColumn(index); // Re-hide the column
    });

    /* window.location.reload();*/

}

function ExportJobTicketListHeader(e) {

    var sheet = e.workbook.sheets[0];

    // List of column names to skip in the export
    var columnsToSkip = ["JobTicketId"];

    // Ensure hidden columns are included in the export
    var grid = $("#JobTicketGrid").data("kendoGrid");
    var visibleColumns = grid.columns;

    for (var i = sheet.columns.length - 1; i >= 0; i--) {
        var column = visibleColumns[i];

        // If the column field or title is in the columnsToSkip list, remove it
        if (columnsToSkip.includes(column.field) || columnsToSkip.includes(column.title)) {
            // Remove the column from the export
            for (var rowIndex = 0; rowIndex < sheet.rows.length; rowIndex++) {
                var row = sheet.rows[rowIndex];
                row.cells.splice(i, 1); // Remove the cell from each row
            }

            // Now remove the column itself
            sheet.columns.splice(i, 1); // Remove the column itself

        }
    }

    // Adjust date format for any date fields
    for (var rowIndex = 1; rowIndex < sheet.rows.length; rowIndex++) {
        var row = sheet.rows[rowIndex];
        for (var cellIndex = 0; cellIndex < row.cells.length; cellIndex++) {
            if (row.cells[cellIndex].value instanceof Date) {
                var date = new Date(row.cells[cellIndex].value);
                var options = {
                    year: 'numeric',
                    month: '2-digit',
                    day: '2-digit'
                };
                var dateExcel = date.toLocaleString('en-US', options);
                dateExcel = dateExcel.replace(',', ''); // Remove the comma from the formatted date
                row.cells[cellIndex].value = dateExcel;
            }
        }
    }

    // Set auto width for all columns
    for (var i = 0; i < sheet.columns.length; i++) {
        sheet.columns[i].width = 120; //default iwdth  
    }
}


function ExportReadyToInvoices() {
    var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");

    // Store the initial hidden state of each column
    var hiddenColumns = [];

    //Unhide all hidden columns before export
    grid.columns.forEach(function (column, index) {
        if (column.hidden) {
            hiddenColumns.push(index);
            grid.showColumn(index);
        }
    });

    grid.saveAsExcel();

    // Restore the hidden state of the columns after export
    hiddenColumns.forEach(function (index) {
        grid.hideColumn(index); // Re-hide the column
    });

    // window.location.reload();

    //gridLoadHideColumnApproved();

}

function ExportReadyToInvoiceListHeader(e) {

    var sheet = e.workbook.sheets[0];

    //// List of column names to skip in the export
    //var columnsToSkip = ["JobTicketId"];

    //// Ensure hidden columns are included in the export
    //var grid = $("#ApprovedJobTicketGrid").data("kendoGrid");
    //var visibleColumns = grid.columns;

    //for (var i = sheet.columns.length - 1; i >= 0; i--) {
    //    var column = visibleColumns[i];

    //    // If the column field or title is in the columnsToSkip list, remove it
    //    if (columnsToSkip.includes(column.field) || columnsToSkip.includes(column.title)) {
    //        // Remove the column from the export
    //        for (var rowIndex = 0; rowIndex < sheet.rows.length; rowIndex++) {
    //            var row = sheet.rows[rowIndex];
    //            row.cells.splice(i, 1); // Remove the cell from each row
    //        }

    //        // Now remove the column itself
    //        sheet.columns.splice(i,1); // Remove the column itself

    //    }

    //}

    // Adjust date format for any date fields
    for (var rowIndex = 1; rowIndex < sheet.rows.length; rowIndex++) {

        var row = sheet.rows[rowIndex];
        for (var cellIndex = 0; cellIndex < row.cells.length; cellIndex++) {
            if (row.cells[cellIndex].value instanceof Date) {
                var date = new Date(row.cells[cellIndex].value);
                var options = {
                    year: 'numeric',
                    month: '2-digit',
                    day: '2-digit'
                };
                var dateExcel = date.toLocaleString('en-US', options);
                dateExcel = dateExcel.replace(',', ''); // Remove the comma from the formatted date
                row.cells[cellIndex].value = dateExcel;
            }
            //if (row.cells[12].value) {
            //    /*var data = row.cells[12].value;*/
            //    row.cells[12].value = '';
            //}
        }
    }

    // Set auto width for all columns
    for (var i = 0; i < sheet.columns.length; i++) {
        sheet.columns[i].width = 120; //default iwdth  
    }

    // List of column indices to remove
    var columnsToRemove = [12]; // Indices of columns to remove 

    //// Remove specified columns and their corresponding cells
    columnsToRemove.sort((a, b) => b - a); // Sort indices in descending order to avoid index shifting
    columnsToRemove.forEach(function (colIndex) {
        // Remove column definition
        if (sheet.columns.length > colIndex) {
            sheet.columns.splice(colIndex, 1);
        }

        // Remove cells from each row
        sheet.rows.forEach(function (row) {
            if (row.cells.length > colIndex) {
                row.cells.splice(colIndex, 1); // Remove cell at the specified index
            }
        });
    });
}



function isMobileView() {
    return window.innerWidth <= 768; // Mobile screen breakpoint (adjust as needed)
}

if (isMobileView()) {
    console.log("Mobile view detected");
    // Perform actions for mobile view
} else {
    console.log("Desktop view detected");
    // Perform actions for desktop view
}

//// Optional: Listen for screen resize events
//window.addEventListener("resize", function () {
//    if (isMobileView()) {
//        console.log("Switched to Mobile view");
//    } else {
//        console.log("Switched to Desktop view");
//    }
//});


function setMobileOrDesktopView() {
    if (isMobileView()) {
        $('#btnMVAddNewEquipments').css('pointer-events', 'unset');
        $('#btnAddNewFleetsmv').css('pointer-events', 'unset');
        $('#btnAddEmployee').css('pointer-events', 'unset');
        $('#btnAddNewHaulMV').css('pointer-events', 'unset');
        $('#btnAddNewServiceMV').css('pointer-events', 'unset');
        $('#btnAddNewMaterialMV').css('pointer-events', 'unset');

        $("#mobileviewjtemp").removeClass('d-none');
        $("#desktopemphead").addClass('d-none');
        $("#desktopemptbldiv").addClass('d-none');

        $("#mobileviewjtfleet").removeClass('d-none');
        $("#desktopfleethead").addClass('d-none');
        $("#desktopfleettbldiv").addClass('d-none');

        $('#mobileviewjtequip').removeClass('d-none');
        $('#desktopequiphead').addClass('d-none');
        $('#desktopequiptbldiv').addClass('d-none');

        $("#mobileviewjthaul").removeClass('d-none');
        $("#desktophaulhead").addClass('d-none');
        $("#desktophaultbldiv").addClass('d-none');

        $("#mobileviewjtservice").removeClass('d-none');
        $("#desktopservicehead").addClass('d-none');
        $("#desktopservicetbldiv").addClass('d-none');

        $("#mobileviewjtmaterial").removeClass('d-none');
        $("#desktopmateriahead").addClass('d-none');
        $("#desktopmateriatbldiv").addClass('d-none');

        //summary hide show
        $("#divtblEmployeesSumaryhead").addClass('d-none');
        $("#divtblEmployeesSumary").addClass('d-none');
        $("#mobileviewjtempsummary").removeClass('d-none');

        $("#divtblfleetsumaryhead").addClass('d-none');
        $("#divtblfleetsumary").addClass('d-none');
        $("#mobileviewjtfleetsummary").removeClass('d-none');

        $("#divtbleqipsumaryhead").addClass('d-none');
        $("#divtbleqipsumary").addClass('d-none');
        $("#mobileviewjtequipsummary").removeClass('d-none');

        $("#divtblhaulsumaryhead").addClass("d-none");
        $("#divtblhaulsumary").addClass("d-none");
        $("#mobileviewjthaulsummary").removeClass('d-none');


        $("#divtblservicesumaryhead").addClass("d-none");
        $("#divtblservicesumary").addClass("d-none");
        $("#mobileviewjtservicesummary").removeClass('d-none');

        $("#divtblmaterialsumaryhead").addClass('d-none');
        $("#divtblmaterialsumary").addClass('d-none');
        $("#mobileviewjtmaterialsummary").removeClass('d-none');

        $('#tblEmployee tbody').html("");
        $('#tblEquipments tbody').html("");
        $('#tblHaul tbody').html("");
        $('#tblServices tbody').html("");
        $('#tblMaterial tbody').html("");
        $('#tblFleet tbody').html("");

        $('.mvselect2').select2({
            tags: true,
            createTag: function (params) {
                const term = $.trim(params.term);
                if (term !== '') {
                    return {
                        id: params.term,
                        text: params.term + ' (Add new)',
                        classes: 'add-new-option'
                    };
                }
            },
            templateResult: function (data) {
                return $('<span>').text(data.text).addClass(data.classes); // Preserve classes
            }
        });

    } else {

        $("#mobileviewjtemp").addClass('d-none');
        $("#desktopemphead").removeClass('d-none');
        $("#desktopemptbldiv").removeClass('d-none');

        $("#mobileviewjtfleet").addClass('d-none');
        $("#desktopfleethead").removeClass('d-none');
        $("#desktopfleettbldiv").removeClass('d-none');

        $('#mobileviewjtequip').addClass('d-none');
        $('#desktopequiphead').removeClass('d-none');
        $('#desktopequiptbldiv').removeClass('d-none');

        $("#mobileviewjthaul").addClass('d-none');
        $("#desktophaulhead").removeClass('d-none');
        $("#desktophaultbldiv").removeClass('d-none');

        $("#mobileviewjtservice").addClass('d-none');
        $("#desktopservicehead").removeClass('d-none');
        $("#desktopservicetbldiv").removeClass('d-none');

        $("#mobileviewjtmaterial").addClass('d-none');
        $("#desktopmateriahead").removeClass('d-none');
        $("#desktopmateriatbldiv").removeClass('d-none');


        //summmary tab
        $("#divtblEmployeesSumaryhead").removeClass('d-none');
        $("#divtblEmployeesSumary").removeClass('d-none');
        $("#mobileviewjtempsummary").addClass('d-none');

        $("#divtblfleetsumaryhead").removeClass('d-none');
        $("#divtblfleetsumary").removeClass('d-none');
        $("#mobileviewjtfleetsummary").addClass('d-none');

        $("#divtbleqipsumaryhead").removeClass('d-none');
        $("#divtbleqipsumary").removeClass('d-none');
        $("#mobileviewjtequipsummary").addClass('d-none');

        $("#divtblhaulsumaryhead").removeClass("d-none");
        $("#divtblhaulsumary").removeClass("d-none");
        $("#mobileviewjthaulsummary").addClass('d-none');

        $("#divtblservicesumaryhead").removeClass("d-none");
        $("#divtblservicesumary").removeClass("d-none");
        $("#mobileviewjtservicesummary").addClass('d-none');

        $("#divtblmaterialsumaryhead").removeClass('d-none');
        $("#divtblmaterialsumary").removeClass('d-none');
        $("#mobileviewjtmaterialsummary").addClass('d-none');

        $('#mobileviewjtemp').html("");
        $('#mobileviewjtfleet').html("");
        $('#mobileviewjtequip').html("");
        $('#mobileviewjthaul').html("");
        $('#mobileviewjtservice').html("");
        $('#mobileviewjtmaterial').html("");
    }
}

// Run once when the page loads
document.addEventListener("DOMContentLoaded", setMobileOrDesktopView);

// Run whenever the window is resized
//window.addEventListener("resize", updateView);


let resizeTimeout;
window.addEventListener("resize", function () {
    clearTimeout(resizeTimeout);
    resizeTimeout = setTimeout(setMobileOrDesktopView, 300); // Adjust debounce time as needed
});

$(document).on('change', '.item-class-dropdown', function () {
    let $row = $(this).closest('.data-item');
    let jtCategory = '';

    if ($row.length > 0) {
        jtCategory = $row.data('category'); // For Web view
    } else {
        // Mobile UI case
        $row = $(this).closest('.container-fluid');
        jtCategory = $row.find('.table-column').data('category');
    }

    const itemClassId = $(this).val();
    const custId = $("#CustomerId").val();
    const projectId = $("#ProjectId").val();
    const branchId = $("#BranchLocationId").val();
    const jobTypeId = $("#JobClassTypeId").val();
    const subCustomerId = $("#SubCustomerId").val();
    const afeNumber = $("input[name='AFENumber']").val()?.trim();

    let leaseLocationId = null;
    if (jtCategory === 'Service') {
        leaseLocationId = $("#LeaseLocationId").val();
    }

    if (!itemClassId) {
        $row.find(".po-dropdown").empty().append('<option value="">-- Select --</option>');
        return;
    }

    // ✅ NEW: Use pre-loaded service data for Service category to eliminate 3-5 second delay
    if (jtCategory === 'Service') {
        const servicePreloadCacheKey = `preload_services_${custId}_${subCustomerId || 'DIRECT'}_${afeNumber || 'NONE'}`;
        const cachedServiceData = jobTicketCache.get(servicePreloadCacheKey);

        if (cachedServiceData && cachedServiceData.ItemClasses) {
            console.log(`🚀 Using PRE-LOADED service data for Item Class ${itemClassId}`);

            const itemClassData = cachedServiceData.ItemClasses.find(ic => ic.Value === itemClassId);
            const serviceList = itemClassData ? itemClassData.Services : [];

            const $poDropdown = $row.find(".po-dropdown");
            $poDropdown.removeClass('select2-services');
            $poDropdown.empty().append('<option value="">-- Select --</option>');

            $.each(serviceList || [], function (i, item) {
                const itemDescription = item.ItemDescription || '';
                const isAsset = item.IsAsset || false;

                $poDropdown.append(
                    `<option value="${item.Value}" data-isasset="${isAsset}" data-description="${itemDescription}">${item.Text}</option>`
                );
            });

            $poDropdown.addClass('select2-services');
            initializeServiceSelect2($row);
            $poDropdown.trigger('change.select2');

            console.log(`✅ Loaded ${serviceList?.length || 0} services instantly for Item Class: ${itemClassId}`);
            return; // Skip the slow API call
        } else {
            console.log(`⚠️ No pre-loaded service data found for key: ${servicePreloadCacheKey} - Falling back to API`);
        }
    }

    let url = '/JobTicket/FillEquipmentPurchaseOrderNo';
    if (jtCategory === 'Fleet') url = '/JobTicket/FillFleetPurchaseOrderNo';
    else if (jtCategory === 'Haul') url = '/JobTicket/FillHaulPurchaseOrderNo';
    else if (jtCategory === 'Service') url = '/JobTicket/FillServicePurchaseOrderNo';
    else if (jtCategory === 'Material') url = '/JobTicket/FillMaterialPurchaseOrderNo';

    $.ajax({
        url: url,
        type: 'POST',
        data: {
            custId: custId,
            projectId: projectId,
            branchId: branchId,
            jobClassTypeId: jobTypeId,
            itemClassId: itemClassId,
            subCustomerId: subCustomerId,
            afeNumber: afeNumber,
            leaseLocationId: leaseLocationId
        },
        beforeSend: function () {
            showLoader();
        },
        success: function (res) {
            const $poDropdown = $row.find(".po-dropdown");
            $poDropdown.removeClass('select2-services'); // Clean old class
            $poDropdown.empty().append('<option value="">-- Select --</option>');

            let poList = [];
            switch (jtCategory) {
                case 'Fleet':
                    poList = res.Data?.ListOfFleetPurchaseOrder ?? [];
                    break;
                case 'Haul':
                    poList = res.Data?.ListOfHaulPurchaseOrder ?? [];
                    break;
                case 'Material':
                    poList = res.Data?.ListOfMaterialPurchaseOrder ?? [];
                    break;
                case 'Service':
                    poList = res.Data?.ListOfServicePurchaseOrder ?? [];
                    $poDropdown.addClass('select2-services');
                    break;
                case 'Equipment':
                    poList = res.Data?.ListOfEquipmentTypePurchaseOrder ?? [];
                    break;
            }

            $.each(poList, function (i, item) {
                const itemDescription = item.ItemDescription || '';
                const isAsset = item.IsAsset || false;

                $poDropdown.append(
                    `<option value="${item.Value}" data-isasset="${isAsset}" data-description="${itemDescription}">${item.Text}</option>`
                );
            });

            if (jtCategory === 'Service') {
                // Re-init only the dropdown we updated
                initializeServiceSelect2($row);
            }

            $poDropdown.trigger('change.select2');
        },
        complete: function () {
            var selectedArr = [];
            $('.ServicesPOListIds').each(function () {
                var selectedval = $(this).val();
                if (selectedval) {
                    selectedArr.push(selectedval);
                }
            });
            $('.ServicesPOListIds').each(function () {
                const $select = $(this);
                $select.find('option').each(function () {
                    const optionVal = $(this).attr('value');
                    if (optionVal && selectedArr.includes(optionVal) && !$select.val()?.includes(optionVal)) {
                        $(this).remove();
                    }
                });
            });
            hideLoader();
        }
    });
});
// Helper: Always returns a consistent object
async function getRemainingImageCount(itemCodeId, afeNumber) {
    try {
        const response = await $.ajax({
            url: `/JobTicket/GetEffectiveImageCount?itemCodeId=${itemCodeId}&afeNumber=${encodeURIComponent(afeNumber)}`,
            method: 'GET'
        });

        // Handles different casing/data wrap styles from your backend
        const payload = response.data || response.Data || response;
        return payload || {
            Required: 0, Uploaded: 0, Remaining: 0, MinRequired: 0,
            IsAfeOverrideActive: false, IsAfeTargetMet: false
        };
    } catch (err) {
        console.error("Error fetching RemainingImageCount:", err);
        return {
            Required: 0, Uploaded: 0, Remaining: 0, MinRequired: 0,
            IsAfeOverrideActive: false, IsAfeTargetMet: false
        };
    }
}




// --- File Upload Handler ---
async function handleFileUpload(file, rowId, poId, itemCodeId) {
    let fileType = file.type.toLowerCase();

    if (!fileType && file.name.toLowerCase().endsWith('.heic')) fileType = 'image/heic';
    if (!fileType && file.name.toLowerCase().endsWith('.heif')) fileType = 'image/heif';
    if (!['image/png', 'image/jpeg', 'image/heic', 'image/heif'].includes(fileType)) {
        alert("Only image files are allowed.");
        return;
    }

    if (fileType === 'image/heic' || fileType === 'image/heif') {
        try {
            const convertedBlob = await heic2any({ blob: file, toType: "image/jpeg", quality: 0.9 });
            file = new File([convertedBlob], file.name.replace(/\.\w+$/, '.jpg'), { type: "image/jpeg" });
        } catch (err) {
            alert("Failed to convert HEIC/HEIF: " + err.message);
            return;
        }
    }

    fileCollection.push(file);
    const fileIndex = fileCollection.length - 1;

    fdata.append(`JobTicketServiceDetailViewmodels[${index}].UploadedImages[${imageIndex}].file`, file);
    //fdata.append(`JobTicketServiceDetailViewModels[${index}].ImageFiles`, file);
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].DisplayName`, file.name);
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].`, file.name);
    // optionally:
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].Latitude`, latitude);
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].Longitude`, longitude);
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].ItemCodeId`, itemCodeId);
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].PurchaseOrderId`, poId);
    fdata.append(`JobTicketServiceDetailViewModels[${index}].UploadedImages[${imageIndex}].RowId`, rowId);

    const previewURL = URL.createObjectURL(file);
    const thumbHtml = `
        <div class="img-box mtp5">
            <a href="#" onClick="removeDiv(this, '0')" id="${file.name}" class="closeimg">
                <i class="fas fa-times"></i>
            </a>
            <div class="file-img align-items-center d-flex text-center w-100">
                <div class="d-table-cell align-middle">
                    <img class="previewImage" src="${previewURL}" alt="${file.name}" style="max-width: 100%; max-height: 100%;"/>
                </div>
            </div>
            <div class="img-name">
                <input type="text" name="JobTicketDocumentsViewModels[${fileIndex}].DisplayName" class="form-control DisplayName" value="${file.name}" placeholder="Enter display name" />
            </div>
            <div class="mt-2 text-muted small">Lat/Long: ${latitude} / ${longitude}</div>
        </div>`;

    $('#documents .browsebtn').before(thumbHtml);
}
let fdata = new FormData(); // Declare globally
let JobTicketDocumentsViewModels = [];
let serviceFiles = {}; // Track files per service row (index)

function getItemCodeIdByIndex(index) {
    // Step 1: Get row using index
    const $row = $(`tr.data-item[data-index="${index}"]`);
    let itemCodeId = $row.data('itemcodeid');

    // Step 2: Check for empty/empty-GUID fallback
    if (!itemCodeId || itemCodeId === "00000000-0000-0000-0000-000000000000") {
        const $select = $(`select[name="ServicesPOListIds"][data-index="${index}"]`);
        const selectedVal = $select.val();

        if (selectedVal && selectedVal.includes(",")) {
            itemCodeId = selectedVal.split(',')[1]; // Get second part after comma
        }
    }

    return itemCodeId;
}

async function handleImageUpload(fileInput, index, timestamp) {
    var isMobileView = window.innerWidth < 768;

    const $input = $(fileInput);
    const files = fileInput.files;
    const fallbackItemCodeId = $input.closest('tr').find('.ServicesPOListIds').val();
    const fallbackPOId = $input.closest('tr.data-item').data('poid');
    const fallbackRowId = $input.closest('tr.data-item').data('rowid');

    var $row = $(`tr.data-item[data-index="${index}"]`);
    if (isMobileView) {
        $row = $input.closest(`.container-fluid`);
    }
    const itemCodeId = getItemCodeIdByIndex(index);
    const poId = $row.data('poid');
    const rowId = $row.data('rowid');

    const afeNumber = $('#AFENumber').val();
    const container = $(`#images-container-${index}`);
    const countSpan = $(`#image-count-${index}`);

    if (!serviceFiles[index]) serviceFiles[index] = [];

    // Loop and preview files, update local session count
    let addedThisSession = 0;
    for (let i = 0; i < files.length; i++) {
        let file = files[i];
        if (!file) continue;
        let fileType = file.type.toLowerCase() || (file.name.endsWith('.heic') ? 'image/heic' : '');
        if (!['image/png', 'image/jpeg', 'image/heic', 'image/heif'].includes(fileType)) {
            toastr.error("Only PNG, JPG, JPEG, HEIC images are allowed.");
            continue;
        }
        if (fileType === 'image/heic' || fileType === 'image/heif') {
            try {
                const convertedBlob = await heic2any({ blob: file, toType: "image/jpeg", quality: 0.9 });
                file = new File([convertedBlob], file.name.replace(/\.\w+$/, '.jpg'), { type: "image/jpeg" });
            } catch (err) {
                toastr.error("HEIC/HEIF conversion failed: " + err.message);
                continue;
            }
        }
        serviceFiles[index].push(file);
        addedThisSession++;

        // Preview UI
        const previewURL = URL.createObjectURL(file);
        const createdBy = "N/A";

        const thumb = `
			<div class="img-box ${isMobileView ? 'mtp10' : 'uploaded-img-box'}" style="width: 75px; margin-top:5px;">
				<a href="#" onClick="removeDiv(this, '0')" id="${file.name}" class="closeimg"><i class="fas fa-times"></i></a>
				<div class="file-img" style="min-height: 60px;">
					<div class="d-table-cell align-middle">
						<img class="thumbnail previewImage" src="${previewURL}" alt="${file.name}" style="width: 73px; height: 60px;" 
							data-lat="${latitude || ''}"
							data-lng="${longitude || ''}"
							data-crby="${createdBy}"
							data-cron="${new Date().toLocaleString()}"
							data-street="${addre?.streetAddress || ''}"
							data-city-state-zip="${addre?.cityStateZip || ''}"
							data-country="${addre?.country || ''}"
							data-timestamp="${addre?.formattedDate || ''}"
                            data-istimestamp="${timestamp}"/>
					</div>
				</div>
				<input type="text" class="DisplayName" value="${file.name}" placeholder="Enter display name" />
				<input type="text" class="isTimestamp" value="${timestamp}" style="display:none"/>                
			</div>`;

        container.append(thumb);
    }

    // Local uploaded (previewed, not yet saved this session)
    let localPendingUploads = container.find("img.thumbnail").length;

    // Now get the global info and update label
    const imageInfo = await getRemainingImageCount(itemCodeId, afeNumber);
    countSpan.text(renderImageCountDisplay(imageInfo, localPendingUploads));
}

async function onImagesSelected(fileInput, index) {
    $("#timestampModal").show();
    $("#yesBtn, #noBtn").off('click');
    $('#yesBtn').on("click", function () {
        handleImageUpload(fileInput, index, "Yes");
        $("#timestampModal").hide();
    });
    $('#noBtn').on("click", function () {
        handleImageUpload(fileInput, index, "No");
        $("#timestampModal").hide();
    });
}
function validateMinImageCountsBeforeSubmit() {
    let isValid = true;
    $('.image-upload-section').each(function () {
        const index = $(this).find('input[type="file"]').attr('id').split('-')[2];
        const min = parseInt($(this).find('input[type="file"]').data('min')) || 0;
        const currentCount = $(this).find("img.thumbnail").length;

        if (currentCount < min) {
            toastr.error(`Line item #${parseInt(index) + 1} requires at least ${min} image(s).`);
            isValid = false;
        }
    });
    return isValid;
}

// PO dropdown or initial load: show correct count
$(document).on('change', '.ServicesPOListIds', async function () {
    const $dropdown = $(this);
    const selectedVal = $dropdown.val(); // "POID,ServiceID"
    const index = $dropdown.data("index");

    if (!selectedVal || index === undefined) return;
    const itemCodeId = selectedVal.split(',')[1];
    const afeNumber = $('#AFENumber').val();

    // Fetch from API and set label
    const imageInfo = await getRemainingImageCount(itemCodeId, afeNumber);
    const localPendingUploads = $(`#images-container-${index} img.thumbnail`).length;
    $(`#image-count-${index}`).text(renderImageCountDisplay(imageInfo, localPendingUploads));
});

// The key UI update function for your display label
function renderImageCountDisplay(imageInfo, pendingUploads) {
    if (!imageInfo) return '0 / 0 images uploaded';
    //if (imageInfo.IsAfeOverrideActive && !imageInfo.IsAfeTargetMet) {
    //    // Max you can upload in this ticket:
    //    let remainingToUpload = imageInfo.Required - imageInfo.Uploaded;
    //    remainingToUpload = remainingToUpload - pendingUploads;
    //    // Clamp for safety
    //    if (remainingToUpload < 0) remainingToUpload = 0;
    //    // Show: (your session uploads) / (remaining AFE slots)
    //    return `${pendingUploads} / ${remainingToUpload} images uploaded`;
    //}
    // Once AFE is fulfilled, or not active, only show local/new uploads
    if (imageInfo.Required == 0) {
        return ``;
    }
    return `${pendingUploads || 0} / ${imageInfo.Required = 0 ? imageInfo.MinRequired : imageInfo.Required} images uploaded`;
}

// Removes a preview and updates count
function removeDiv(that, Id) {
    const $imgBox = $(that).closest('.img-box');
    const container = $imgBox.closest('.uploaded-images-list');
    const index = container.attr('id').replace('images-container-', '');
    const countSpan = $(`#image-count-${index}`);
    // Remove file from session
    const fileNameToRemove = that.id;
    serviceFiles[index] = (serviceFiles[index] || []).filter(f => f.name !== fileNameToRemove);
    $imgBox.remove();

    // Recompute pending uploads
    const localPendingUploads = container.find("img.thumbnail").length;
    // It's safe to fetch last-used itemCodeId for row
    const itemCodeId = $(`#file-input-${index}`).data('itemcodeid');
    const afeNumber = $('#AFENumber').val();

    // Recompute image info (async, so update UI after promise)
    getRemainingImageCount(itemCodeId, afeNumber).then(imageInfo => {
        countSpan.text(renderImageCountDisplay(imageInfo, localPendingUploads));
    });
}



//$(document).on('focus', '.select2-services', function () {
//    const $this = $(this);
//    if (!$this.data('select2')) {
//        $this.select2({
//            width: '100%',
//            placeholder: "-- Select --",
//            allowClear: true,
//            dropdownParent: $('body'),
//            templateResult: formatServiceDropdown,
//            templateSelection: formatServiceSelection,
//            escapeMarkup: function (markup) {
//                return markup;
//            }
//        });
//    }
//});

// Trigger FeetIsMarkUp() if markup is checked on load for each Fleet row
$("#tblFleet tbody tr").each(function () {
    var $row = $(this);
    var $markupCheckbox = $row.find(".IsMarkUp");

    if ($markupCheckbox.prop("checked")) {
        FeetIsMarkUp($markupCheckbox.get(0));
    }
});

// Trigger EquipIsMarkUp if markup is checked on load for Equipment rows
$("#tblEquipments tbody tr").each(function () {
    var $row = $(this);
    var $markupCheckbox = $row.find(".IsMarkUp");

    if ($markupCheckbox.prop("checked")) {
        EquipIsMarkUp($markupCheckbox.get(0), 'Equpment');

        // Also trigger tax calculation if Quantity > 0
        var $qtyInput = $row.find(".qty");
        var quantity = parseFloat($qtyInput.val()) || 0;

        if (quantity > 0) {
            CalculationTaxesPOS($qtyInput.get(0), true, 3); // 3 = Equipment
        }
    }
});


function OpenGalleryModal(serviceId, index) {
    console.log('serviceId', serviceId);
    console.log('AFENumber', $('#AFENumber').val()); 
    FetchServiceImagesForModal(serviceId,index)
}

function FetchServiceImagesForModal(serviceId, index) {
    $.ajax({
        url: '/JobTicket/FetchServiceImagesForModal',
        type: 'GET',
        data: {
            afeNo: $('#AFENumber').val(),
            serviceId: serviceId
        },
        success: function (response) {
            console.log("FetchServiceImagesForModal response:", response); 
            if (response && response.success == true ) {
                let imageArray = JSON.parse(response.imageData); 
                renderPhotosForModal(imageArray, index);
                $('#galleryModal').modal('show');
            }
        },
        error: function (xhr) {
            console.error("AJAX Error:", xhr);
            toastr.error("An error occurred while fetching images for modal.", "Error");
        }
    });
}

let galleryRowIndex = 0;
function renderPhotosForModal(imageArray, index) {  

    galleryRowIndex = index;
    const container = $(`#images-container-${galleryRowIndex}`);
    var $grid = $('#photoGrid');
    $grid.empty();

    imageArray.forEach(img => {   
            let exists = container.find(".img-box .DisplayName").filter(function () {
                return $(this).val().trim() === img.FileName;
            }).length > 0;
        if (!exists) {
            var imgUrl = img.ImageFullPath + "?_ts = " + new Date().getTime();
            var imgDiv = `<div class="open-photo col-6 col-sm-4 col-md-3 col-lg-2 mb-4">
                <div class="position-relative photo-card">
                    <input type="checkbox"
                            id="grid-photo-${img.DocumentId}"
                            class="photo-checkbox form-check-input position-absolute" />
                    <label for="grid-photo-${img.DocumentId}" class="d-block photo-lable bg-white overflow-hidden text-decoration-none">  </label>
                            <div class="open-photo"
                            data-id="${img.DocumentId}"  
                            data-FileName="${img.FileName}" 
                            data-CityStateZip="${img.CityStateZip}"
                            data-Street="${img.Street}"
                            data-Country="${img.Country}"
                            data-Latitude="${img.Latitude}"
                            data-Longitude="${img.Longitude}"
                            data-IsTimestamp="No"
                            data-FormattedDate="${img.FormattedDate}"
                            data-JobTicketId="${img.JobTicketId}"
                            data-Index="${index}"
                            >
                            <img src="${imgUrl}"
                                id="img_${img.ImageId}"
                                alt="Underground conduit installation"
                                class="w-100 img_${img.ImageId}"
                                style="height: 130px; object-fit: cover;"
                                onerror="this.onerror=null;this.src='https://placehold.co/400x300/ef4444/ffffff?text=Image+Error';"  crossorigin="anonymous"/> 
                    </div>
                </div>
            </div>`;
            $grid.append(imgDiv);
        }
    });

    
} 


function imgSrcToFile(imgElement, fileName, mimeType = "image/jpeg") {
    return new Promise((resolve) => {
        const canvas = document.createElement("canvas");
        const ctx = canvas.getContext("2d");

        canvas.width = imgElement.naturalWidth;
        canvas.height = imgElement.naturalHeight;

        ctx.drawImage(imgElement, 0, 0);

        canvas.toBlob((blob) => {
            const file = new File([blob], fileName, { type: mimeType });
            resolve(file);
        }, mimeType);
    });
}


async function selectImagesFromGallery() { 
    let images = document.querySelectorAll("#photoGrid img");
    let selected = Array.from(images).filter(img => {
        let checkbox = img.closest(".photo-card").querySelector(".photo-checkbox");
        return checkbox && checkbox.checked;
    });

    if (selected.length === 0) {
        container.style.display = "none";
        alert("No images selected!");
        return;
    }

    const container = $(`#images-container-${galleryRowIndex}`);
    const countSpan = $(`#image-count-${galleryRowIndex}`);

    if (!serviceFiles[galleryRowIndex]) serviceFiles[galleryRowIndex] = [];

    for (let i = 0; i < selected.length; i++) { 
        let img = selected[i];

        let txtData = img.closest(".open-photo");

        let id = $(txtData).data('id');
        let fileName = $(txtData).data('filename');
        let cityStateZip = $(txtData).data('citystatezip');
        let street = $(txtData).data('street');
        let country = $(txtData).data('country');
        let latitude = $(txtData).data('latitude');
        let longitude = $(txtData).data('longitude');
        let timestamp = $(txtData).data('istimestamp');
        let formattedDate = $(txtData).data('formatteddate'); 


        const file = await imgSrcToFile(img, fileName, "image/jpeg");


        serviceFiles[galleryRowIndex].push(file);

        // Preview UI
        const previewURL = URL.createObjectURL(file);
        const createdBy = "N/A";

        let exists = container.find(".img-box .DisplayName").filter(function () {
            return $(this).text().trim() === fileName;
        }).length > 0;

        if (!exists) {
            const thumb = `
	        <div class="img-box ${isMobileView ? 'mtp10' : 'uploaded-img-box'}" style="width: 75px; margin-top:5px;">
		        <a href="#" onClick="removeDiv(this, '0')" id="${fileName}" class="closeimg"><i class="fas fa-times"></i></a>
		        <div class="file-img" style="min-height: 60px;">
			        <div class="d-table-cell align-middle">
				        <img class="thumbnail previewImage" src="${previewURL}" alt="${fileName}" style="width: 73px; height: 60px;" 
					        data-lat="${latitude || ''}"
					        data-lng="${longitude || ''}"
					        data-crby="${createdBy}"
					        data-cron="${new Date().toLocaleString()}"
					        data-street="${street || ''}"
					        data-city-state-zip="${cityStateZip || ''}"
					        data-country="${country || ''}"
					        data-timestamp="${formattedDate || ''}"
                            data-istimestamp="No"/>
			        </div>
		        </div>
		        <input type="text" class="DisplayName" value="${fileName}" placeholder="Enter display name" />
		        <input type="text" class="isTimestamp" value="${timestamp}" style="display:none"/>                
	        </div>`;
            container.append(thumb);
        }
    }

    $('#galleryModal').modal('hide');
}