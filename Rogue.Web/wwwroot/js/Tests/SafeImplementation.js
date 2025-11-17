// Safe Implementation Helper - Provides rollback and monitoring
// Use this to safely implement dropdown changes with automatic rollback

class SafeDropdownImplementation {
    constructor() {
        this.changes = [];
        this.originalFunctions = {};
        this.monitoringActive = false;
        this.errors = [];
    }

    // Save original function before overriding
    saveOriginal(name, fn) {
        this.originalFunctions[name] = fn;
        console.log(`💾 Saved original: ${name}`);
    }

    // Apply change with automatic rollback on error
    safeApply(changeName, implementationFn, testFn) {
        console.log(`🔄 Applying: ${changeName}`);
        
        try {
            // Apply the change
            const result = implementationFn();
            
            // Test if it works
            if (testFn && !testFn()) {
                throw new Error(`Test failed for ${changeName}`);
            }
            
            this.changes.push({
                name: changeName,
                status: 'success',
                timestamp: new Date().toISOString()
            });
            
            console.log(`✅ Successfully applied: ${changeName}`);
            return result;
            
        } catch (error) {
            console.error(`❌ Failed to apply ${changeName}:`, error);
            this.errors.push({ changeName, error: error.message });
            
            // Attempt rollback
            this.rollbackChange(changeName);
            throw error;
        }
    }

    // Rollback a specific change
    rollbackChange(changeName) {
        console.log(`🔄 Rolling back: ${changeName}`);
        
        if (this.originalFunctions[changeName]) {
            try {
                this.originalFunctions[changeName]();
                console.log(`✅ Rolled back: ${changeName}`);
            } catch (error) {
                console.error(`❌ Rollback failed for ${changeName}:`, error);
            }
        }
    }

    // Rollback all changes
    rollbackAll() {
        console.log("🔄 Rolling back ALL changes...");
        
        Object.keys(this.originalFunctions).forEach(changeName => {
            this.rollbackChange(changeName);
        });
        
        // Reload page as last resort
        if (this.errors.length > 0) {
            console.warn("⚠️ Some rollbacks failed. Reloading page...");
            setTimeout(() => window.location.reload(), 2000);
        }
    }

    // Start monitoring for errors
    startMonitoring() {
        if (this.monitoringActive) return;
        
        this.monitoringActive = true;
        console.log("👁️ Starting error monitoring...");
        
        // Monitor global errors
        window.addEventListener('error', (event) => {
            if (event.message.includes('dropdown') || event.message.includes('select')) {
                console.error("🚨 Dropdown-related error detected:", event.message);
                this.errors.push({
                    type: 'global',
                    message: event.message,
                    filename: event.filename,
                    line: event.lineno
                });
                
                if (this.errors.length > 3) {
                    console.warn("🚨 Too many errors! Rolling back all changes...");
                    this.rollbackAll();
                }
            }
        });

        // Monitor AJAX errors
        $(document).ajaxError((event, xhr, settings) => {
            if (settings.url.includes('Ddl') || settings.url.includes('dropdown')) {
                console.error("🚨 Dropdown AJAX error:", settings.url, xhr.status);
                this.errors.push({
                    type: 'ajax',
                    url: settings.url,
                    status: xhr.status
                });
            }
        });
    }

    // Stop monitoring
    stopMonitoring() {
        this.monitoringActive = false;
        console.log("👁️ Stopped error monitoring");
    }
}

// Safe implementation examples
const safeImpl = new SafeDropdownImplementation();

// Example: Safely add error handling to existing AJAX calls
function safelyAddErrorHandling() {
    safeImpl.startMonitoring();
    
    // Save original jQuery ajax function
    const originalAjax = $.ajax;
    safeImpl.saveOriginal('jquery.ajax', () => {
        $.ajax = originalAjax;
    });
    
    // Apply enhanced error handling
    safeImpl.safeApply(
        'enhanced-error-handling',
        () => {
            $.ajax = function(options) {
                const originalError = options.error || function() {};
                
                options.error = function(xhr, status, error) {
                    // Enhanced error handling
                    console.error("AJAX Error:", error);
                    if (xhr.status === 401) {
                        window.location.href = '/Home/Logout';
                    } else {
                        toastr.error("Failed to load data. Please refresh.", "Error");
                    }
                    
                    // Call original error handler
                    originalError.apply(this, arguments);
                };
                
                return originalAjax.call(this, options);
            };
        },
        () => {
            // Test that AJAX still works
            try {
                $.ajax({ url: '/test', error: () => {} });
                return true;
            } catch (e) {
                return false;
            }
        }
    );
}

// Example: Safely add dropdown helper
function safelyAddDropdownHelper() {
    safeImpl.safeApply(
        'dropdown-helper',
        () => {
            window.DropdownHelper = {
                load: function(url, selector, options = {}) {
                    const $dropdown = $(selector);
                    $dropdown.prop('disabled', true).empty().append('<option>Loading...</option>');
                    
                    return $.ajax({
                        url: url,
                        type: "GET",
                        dataType: "json",
                        timeout: 10000,
                        success: function (response) {
                            $dropdown.prop('disabled', false).empty();
                            $dropdown.append(`<option value="">${options.placeholder || '-- Select --'}</option>`);
                            
                            if (response.Code === 200 && response.Data) {
                                response.Data.forEach(item => {
                                    $dropdown.append(`<option value="${item.Value}">${item.Text}</option>`);
                                });
                                $dropdown.trigger('change');
                            }
                        },
                        error: function (xhr) {
                            $dropdown.prop('disabled', false).empty().append('<option>Error loading data</option>');
                            console.error(`Dropdown load failed for ${selector}:`, xhr);
                        }
                    });
                }
            };
        },
        () => {
            // Test that helper exists and works
            return typeof window.DropdownHelper === 'object' && 
                   typeof window.DropdownHelper.load === 'function';
        }
    );
}

// Export for use
window.SafeDropdownImplementation = SafeDropdownImplementation;