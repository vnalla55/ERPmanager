// Regression Test Suite - Run AFTER implementing changes
// Compares results with baseline to catch any breaking changes

class DropdownRegressionTest {
    constructor() {
        this.baseline = null;
        this.current = {};
        this.regressions = [];
        this.improvements = [];
    }

    loadBaseline() {
        const stored = localStorage.getItem('dropdownBaseline');
        if (!stored) {
            throw new Error("❌ No baseline found! Run DropdownBaselineTest first.");
        }
        this.baseline = JSON.parse(stored);
        console.log("📊 Baseline loaded from:", this.baseline.timestamp);
        return this.baseline;
    }

    // Test that all dropdowns still work
    async testDropdownFunctionality() {
        console.log("🔄 Testing Dropdown Functionality...");
        
        const results = {
            working: 0,
            broken: 0,
            errors: []
        };

        // Test each dropdown type
        $('select').each((index, element) => {
            const $dropdown = $(element);
            const id = element.id || `dropdown-${index}`;
            
            try {
                // Test if dropdown responds to basic operations
                const originalValue = $dropdown.val();
                const options = $dropdown.find('option');
                
                if (options.length > 1) {
                    // Try to change value
                    const newValue = options.eq(1).val();
                    $dropdown.val(newValue).trigger('change');
                    
                    // Check if change was successful
                    if ($dropdown.val() === newValue) {
                        results.working++;
                        // Restore original value
                        $dropdown.val(originalValue).trigger('change');
                    } else {
                        results.broken++;
                        results.errors.push(`${id}: Failed to change value`);
                    }
                } else {
                    results.working++; // Empty dropdown is still functional
                }
                
            } catch (error) {
                results.broken++;
                results.errors.push(`${id}: ${error.message}`);
            }
        });

        this.current.functionality = results;
        return results;
    }

    // Test AJAX endpoints still work
    async testEndpointRegression() {
        console.log("🌐 Testing Endpoint Regression...");
        
        const baselineEndpoints = this.baseline.results.endpoints || {};
        const currentResults = {};
        
        for (const [endpoint, baselineResult] of Object.entries(baselineEndpoints)) {
            try {
                const response = await $.ajax({
                    url: endpoint,
                    type: 'GET',
                    timeout: 5000
                });
                
                currentResults[endpoint] = {
                    status: 'success',
                    code: response.Code,
                    hasData: !!(response.Data && response.Data.length)
                };
                
                // Compare with baseline
                if (baselineResult.status === 'success' && response.Code !== baselineResult.code) {
                    this.regressions.push(`${endpoint}: Response code changed from ${baselineResult.code} to ${response.Code}`);
                }
                
            } catch (error) {
                currentResults[endpoint] = {
                    status: 'error',
                    error: error.status || 'timeout'
                };
                
                if (baselineResult.status === 'success') {
                    this.regressions.push(`${endpoint}: Went from working to broken (${error.statusText})`);
                }
            }
        }
        
        this.current.endpoints = currentResults;
        return currentResults;
    }

    // Test performance hasn't degraded
    testPerformanceRegression() {
        console.log("⚡ Testing Performance Regression...");
        
        const start = performance.now();
        
        // Same test as baseline
        const testDropdowns = $('select').slice(0, 10);
        testDropdowns.each(function() {
            if (!$(this).hasClass('select2-hidden-accessible')) {
                $(this).select2();
                $(this).select2('destroy');
            }
        });
        
        const end = performance.now();
        const currentTime = end - start;
        
        const baselineTime = this.baseline.results.performance?.dropdownInitTime || 0;
        const performance = {
            currentTime,
            baselineTime,
            difference: currentTime - baselineTime,
            percentChange: baselineTime > 0 ? ((currentTime - baselineTime) / baselineTime * 100) : 0
        };
        
        if (performance.percentChange > 50) {
            this.regressions.push(`Performance degraded by ${performance.percentChange.toFixed(1)}%`);
        } else if (performance.percentChange < -20) {
            this.improvements.push(`Performance improved by ${Math.abs(performance.percentChange).toFixed(1)}%`);
        }
        
        this.current.performance = performance;
        return performance;
    }

    // Test event handlers still work
    testEventRegression() {
        console.log("⚡ Testing Event Handler Regression...");
        
        const events = {
            tested: 0,
            working: 0,
            broken: []
        };

        // Test state change events
        $('#StateId').each(function() {
            events.tested++;
            
            const $state = $(this);
            const initialCountyOptions = $('#CountyId option').length;
            
            $state.trigger('change');
            
            // Simple check - if this doesn't throw an error, it's working
            setTimeout(() => {
                const finalCountyOptions = $('#CountyId option').length;
                if (finalCountyOptions >= initialCountyOptions) {
                    events.working++;
                } else {
                    events.broken.push('StateId change event');
                }
            }, 100);
        });

        this.current.events = events;
        return events;
    }

    // Main regression test
    async runRegressionTest() {
        console.log("🔍 Starting Regression Test");
        console.log("=" .repeat(50));
        
        try {
            this.loadBaseline();
            
            await this.testDropdownFunctionality();
            await this.testEndpointRegression();
            this.testPerformanceRegression();
            this.testEventRegression();
            
            // Generate report
            this.generateReport();
            
            if (this.regressions.length === 0) {
                console.log("✅ NO REGRESSIONS FOUND! Changes are safe.");
                return { success: true, regressions: [], improvements: this.improvements };
            } else {
                console.error("❌ REGRESSIONS DETECTED:", this.regressions);
                return { success: false, regressions: this.regressions, improvements: this.improvements };
            }
            
        } catch (error) {
            console.error("💥 Regression test failed:", error);
            return { success: false, error: error.message };
        }
    }

    generateReport() {
        console.log("\n📋 REGRESSION TEST REPORT");
        console.log("=" .repeat(30));
        
        console.log("\n🔍 SUMMARY:");
        console.log(`• Regressions: ${this.regressions.length}`);
        console.log(`• Improvements: ${this.improvements.length}`);
        
        if (this.current.functionality) {
            console.log(`• Working Dropdowns: ${this.current.functionality.working}`);
            console.log(`• Broken Dropdowns: ${this.current.functionality.broken}`);
        }
        
        if (this.regressions.length > 0) {
            console.log("\n❌ REGRESSIONS:");
            this.regressions.forEach(r => console.log(`  • ${r}`));
        }
        
        if (this.improvements.length > 0) {
            console.log("\n✅ IMPROVEMENTS:");
            this.improvements.forEach(i => console.log(`  • ${i}`));
        }
        
        // Save results
        localStorage.setItem('dropdownRegressionTest', JSON.stringify({
            timestamp: new Date().toISOString(),
            regressions: this.regressions,
            improvements: this.improvements,
            current: this.current
        }));
    }
}

// Usage: Run this AFTER implementing changes
// const regression = new DropdownRegressionTest();
// const result = await regression.runRegressionTest();