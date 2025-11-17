// Dropdown Baseline Test Suite
// Run this BEFORE making any changes to establish baseline

class DropdownBaselineTest {
    constructor() {
        this.results = {};
        this.errors = [];
        this.warnings = [];
    }

    // 1. INVENTORY ALL DROPDOWNS
    inventoryDropdowns() {
        console.log("📊 Starting Dropdown Inventory...");
        
        const dropdowns = {
            select2: $('[data-select2-id], .select2-hidden-accessible').length,
            chosen: $('.chosen-container').length,
            selectpicker: $('.selectpicker').length,
            native: $('select:not(.select2-hidden-accessible):not(.chosen-select):not(.selectpicker)').length
        };

        console.log("Dropdown Inventory:", dropdowns);
        this.results.inventory = dropdowns;
        return dropdowns;
    }

    // 2. TEST ALL AJAX ENDPOINTS
    async testAjaxEndpoints() {
        console.log("🌐 Testing AJAX Endpoints...");
        
        const endpoints = [
            '/LeaseLocation/FillCountyDdl?stateId=1',
            '/LeaseLocation/FillCityDdl?countyId=1', 
            '/Common/GetSubCustomers?customerId=1',
            '/ManageAsset/CustomerRepDdl?customerId=1'
        ];

        const results = {};
        
        for (const endpoint of endpoints) {
            try {
                const response = await $.ajax({
                    url: endpoint,
                    type: 'GET',
                    timeout: 5000
                });
                results[endpoint] = {
                    status: 'success',
                    code: response.Code,
                    hasData: !!(response.Data && response.Data.length)
                };
            } catch (error) {
                results[endpoint] = {
                    status: 'error',
                    error: error.status || 'timeout'
                };
                this.errors.push(`❌ ${endpoint}: ${error.statusText}`);
            }
        }
        
        this.results.endpoints = results;
        return results;
    }

    // 3. TEST EVENT HANDLERS
    testEventHandlers() {
        console.log("⚡ Testing Event Handlers...");
        
        const events = [];
        
        // Test state/county/city chain
        const $stateDropdown = $('#StateId');
        if ($stateDropdown.length) {
            // Simulate change event
            $stateDropdown.trigger('change');
            events.push('StateId change event fired');
        }
        
        // Test chosen events
        $('.chosen-select').each(function() {
            const $this = $(this);
            if ($this.data('chosen')) {
                $this.trigger('chosen:updated');
                events.push(`Chosen updated: ${this.id || 'unnamed'}`);
            }
        });
        
        // Test select2 events  
        $('.select2-hidden-accessible').each(function() {
            const $this = $(this);
            $this.trigger('change.select2');
            events.push(`Select2 updated: ${this.id || 'unnamed'}`);
        });
        
        this.results.events = events;
        return events;
    }

    // 4. TEST USER WORKFLOWS
    async testUserWorkflows() {
        console.log("👤 Testing User Workflows...");
        
        const workflows = [];
        
        // Test: State → County → City cascade
        if ($('#StateId').length && $('#CountyId').length) {
            const initialCountyOptions = $('#CountyId option').length;
            $('#StateId').val('1').trigger('change');
            
            // Wait for AJAX
            await new Promise(resolve => setTimeout(resolve, 2000));
            
            const finalCountyOptions = $('#CountyId option').length;
            workflows.push({
                test: 'State-County Cascade',
                success: finalCountyOptions > initialCountyOptions,
                details: `Options: ${initialCountyOptions} → ${finalCountyOptions}`
            });
        }
        
        this.results.workflows = workflows;
        return workflows;
    }

    // 5. PERFORMANCE TEST
    performanceTest() {
        console.log("⚡ Running Performance Tests...");
        
        const start = performance.now();
        
        // Test dropdown initialization time
        const testDropdowns = $('select').slice(0, 10);
        testDropdowns.each(function() {
            if (!$(this).hasClass('select2-hidden-accessible')) {
                $(this).select2(); // Test initialization
                $(this).select2('destroy'); // Clean up
            }
        });
        
        const end = performance.now();
        const initTime = end - start;
        
        this.results.performance = {
            dropdownInitTime: initTime,
            totalDropdowns: $('select').length,
            avgTimePerDropdown: initTime / Math.min(10, $('select').length)
        };
        
        return this.results.performance;
    }

    // RUN ALL TESTS
    async runAll() {
        console.log("🚀 Starting Comprehensive Dropdown Baseline Test");
        console.log("=" .repeat(50));
        
        try {
            this.inventoryDropdowns();
            await this.testAjaxEndpoints();
            this.testEventHandlers();
            await this.testUserWorkflows();
            this.performanceTest();
            
            console.log("✅ Baseline Test Complete!");
            console.log("Results:", this.results);
            
            if (this.errors.length > 0) {
                console.error("❌ Errors found:", this.errors);
            }
            
            // Save results for comparison after changes
            localStorage.setItem('dropdownBaseline', JSON.stringify({
                timestamp: new Date().toISOString(),
                results: this.results,
                errors: this.errors,
                warnings: this.warnings
            }));
            
            return this.results;
            
        } catch (error) {
            console.error("💥 Baseline test failed:", error);
            throw error;
        }
    }
}

// Usage: Run this in browser console before making changes
// const baseline = new DropdownBaselineTest();
// baseline.runAll();