# SQL Server Execution Plan Analyzer MCP Server Specification

**Last Updated:** 2025-11-18
**Status:** DRAFT - Specification for Implementation
**Category:** MCP Server Development
**Owner:** SoloManager Development Team

---

## Overview

The **Execution Plan Analyzer MCP Server** (`execution-plan-analyzer-mcp-server`) provides automated analysis of SQL Server execution plans to identify performance bottlenecks, missing indexes, and optimization opportunities. This MCP server integrates with the `sql-execution-plan-analyzer` agent to provide comprehensive query performance analysis for the SoloManager application.

### What This MCP Server Provides

1. **XML Execution Plan Parsing** - Parse SQL Server's XML execution plans to extract operation details
2. **Bottleneck Detection** - Identify table scans, key lookups, and expensive operations
3. **Index Recommendations** - Generate CREATE INDEX statements based on plan analysis
4. **Cost Estimation** - Calculate query cost from execution plan metrics
5. **Before/After Comparison** - Compare execution plans to validate optimizations
6. **Join Performance Analysis** - Analyze join strategies and identify inefficiencies

### SQL Server Execution Plan Analysis Capabilities

SQL Server execution plans provide detailed information about:
- **Physical operators**: Index Scan, Table Scan, Index Seek, Key Lookup, Nested Loop Join
- **Cost metrics**: Estimated CPU cost, I/O cost, estimated rows, actual rows
- **Missing indexes**: SQL Server's recommended indexes from plan cache
- **Statistics**: Cardinality estimates, actual vs estimated row counts
- **Parallelism**: Degree of parallelism, parallel operators

### Integration with sql-execution-plan-analyzer Agent

The agent uses this MCP server to:
1. Parse execution plans retrieved via SQL queries
2. Identify performance bottlenecks in SoloManager queries
3. Generate index creation scripts for deployment
4. Validate that indexes improve query performance
5. Provide actionable recommendations for developers

---

## MCP Server Architecture

### TypeScript SDK Pattern

```
execution-plan-analyzer-mcp-server/
├── src/
│   ├── index.ts              # MCP server main entry point
│   ├── parser.ts             # XML execution plan parser
│   ├── analyzer.ts           # Bottleneck analysis logic
│   ├── recommendations.ts    # Index recommendation engine
│   ├── types.ts              # TypeScript type definitions
│   └── utils.ts              # Utility functions
├── tests/
│   ├── parser.test.ts        # Unit tests for parser
│   ├── analyzer.test.ts      # Unit tests for analyzer
│   └── fixtures/             # Sample execution plans
│       ├── table-scan.xml
│       ├── key-lookup.xml
│       └── join-heavy.xml
├── package.json              # Dependencies
├── tsconfig.json             # TypeScript configuration
├── README.md                 # Server documentation
└── .env.example              # Environment variables template
```

### Dependencies (package.json)

```json
{
  "name": "execution-plan-analyzer-mcp-server",
  "version": "1.0.0",
  "description": "MCP server for analyzing SQL Server execution plans",
  "main": "dist/index.js",
  "scripts": {
    "build": "tsc",
    "dev": "ts-node src/index.ts",
    "test": "jest",
    "lint": "eslint src/**/*.ts"
  },
  "dependencies": {
    "@anthropic/mcp-server-sdk": "^0.1.0",
    "fast-xml-parser": "^4.3.0",
    "zod": "^3.22.0"
  },
  "devDependencies": {
    "@types/node": "^20.10.0",
    "typescript": "^5.3.0",
    "ts-node": "^10.9.0",
    "jest": "^29.7.0",
    "@types/jest": "^29.5.0",
    "eslint": "^8.55.0"
  }
}
```

---

## Tools to Implement (7 Tools)

### Tool 1: `parse_execution_plan`

**Purpose:** Parse SQL Server XML execution plan and extract all operations with cost metrics.

**Input Schema:**
```typescript
{
  executionPlanXml: string;  // SQL Server execution plan XML
  includeDetails?: boolean;  // Include detailed operator properties (default: true)
}
```

**Output Schema:**
```typescript
{
  operations: Array<{
    operatorType: string;           // e.g., "Table Scan", "Index Seek"
    tableName: string;              // e.g., "dbo.Users"
    indexName?: string;             // e.g., "IX_Users_EmailId"
    estimatedCost: number;          // Estimated operator cost
    estimatedRows: number;          // Estimated rows returned
    actualRows?: number;            // Actual rows (if available)
    physicalOperation: string;      // Physical operation name
    logicalOperation: string;       // Logical operation name
    columns?: string[];             // Columns referenced
    predicates?: string[];          // Filter predicates
    depth: number;                  // Nesting depth in plan tree
  }>;
  totalCost: number;                // Total query cost
  missingIndexes: Array<{
    impact: number;                 // Impact percentage (0-100)
    table: string;                  // Table name
    equalityColumns: string[];      // Columns for WHERE =
    inequalityColumns: string[];    // Columns for WHERE >, <
    includedColumns: string[];      // Columns to INCLUDE
  }>;
  warnings: string[];               // Plan warnings (e.g., implicit conversions)
}
```

**Example Output:**
```typescript
{
  operations: [
    {
      operatorType: "Table Scan",
      tableName: "dbo.JobTicket",
      estimatedCost: 15.2341,
      estimatedRows: 50000,
      actualRows: 48523,
      physicalOperation: "Table Scan",
      logicalOperation: "Table Scan",
      columns: ["JobTicketId", "JobTicketNo", "Status", "CreatedDate"],
      predicates: ["[Status] = 'Active'"],
      depth: 0
    },
    {
      operatorType: "Index Seek",
      tableName: "dbo.Users",
      indexName: "PK_Users",
      estimatedCost: 0.0032,
      estimatedRows: 1,
      physicalOperation: "Index Seek",
      logicalOperation: "Clustered Index Seek",
      columns: ["UserId", "EmailId", "FullName"],
      depth: 1
    }
  ],
  totalCost: 15.2373,
  missingIndexes: [
    {
      impact: 95.4,
      table: "dbo.JobTicket",
      equalityColumns: ["Status"],
      inequalityColumns: [],
      includedColumns: ["JobTicketNo", "CreatedDate"]
    }
  ],
  warnings: []
}
```

---

### Tool 2: `find_table_scans`

**Purpose:** Identify all table scan operations in execution plan (indicate missing indexes).

**Input Schema:**
```typescript
{
  executionPlanXml: string;   // SQL Server execution plan XML
  minCost?: number;           // Minimum cost threshold (default: 1.0)
}
```

**Output Schema:**
```typescript
{
  tableScans: Array<{
    tableName: string;          // e.g., "dbo.Invoice"
    estimatedCost: number;      // Cost of table scan
    estimatedRows: number;      // Rows scanned
    predicates: string[];       // Filter conditions
    recommendation: {
      indexName: string;        // Suggested index name
      columns: string[];        // Columns to index
      includeColumns: string[]; // Columns to INCLUDE
      createIndexSql: string;   // CREATE INDEX statement
    };
  }>;
  totalImpact: number;          // Combined cost of all table scans
}
```

**Example Output:**
```typescript
{
  tableScans: [
    {
      tableName: "dbo.JobTicket",
      estimatedCost: 15.2341,
      estimatedRows: 50000,
      predicates: ["[Status] = 'Active'", "[CreatedDate] >= '2025-01-01'"],
      recommendation: {
        indexName: "IX_JobTicket_Status_CreatedDate",
        columns: ["Status", "CreatedDate"],
        includeColumns: ["JobTicketNo", "CustomerName"],
        createIndexSql: `CREATE NONCLUSTERED INDEX [IX_JobTicket_Status_CreatedDate]
ON [dbo].[JobTicket] ([Status], [CreatedDate])
INCLUDE ([JobTicketNo], [CustomerName]);`
      }
    }
  ],
  totalImpact: 15.2341
}
```

---

### Tool 3: `find_key_lookups`

**Purpose:** Identify key lookup operations (indicate need for covering indexes).

**Input Schema:**
```typescript
{
  executionPlanXml: string;   // SQL Server execution plan XML
  minCost?: number;           // Minimum cost threshold (default: 0.5)
}
```

**Output Schema:**
```typescript
{
  keyLookups: Array<{
    tableName: string;              // e.g., "dbo.Users"
    existingIndex: string;          // Index used for seek
    lookupCost: number;             // Cost of key lookup
    estimatedRows: number;          // Rows requiring lookup
    columnsNeeded: string[];        // Columns fetched via lookup
    recommendation: {
      action: string;               // "Add INCLUDE columns" | "Create new index"
      indexName: string;            // Index to modify/create
      includeColumns: string[];     // Columns to add to INCLUDE
      createOrAlterSql: string;     // SQL statement
    };
  }>;
  totalImpact: number;              // Combined cost of all lookups
}
```

**Example Output:**
```typescript
{
  keyLookups: [
    {
      tableName: "dbo.Users",
      existingIndex: "IX_Users_EmailId",
      lookupCost: 2.3456,
      estimatedRows: 1500,
      columnsNeeded: ["FullName", "PhoneNumber", "RoleId"],
      recommendation: {
        action: "Add INCLUDE columns",
        indexName: "IX_Users_EmailId",
        includeColumns: ["FullName", "PhoneNumber", "RoleId"],
        createOrAlterSql: `-- Drop existing index
DROP INDEX [IX_Users_EmailId] ON [dbo].[Users];

-- Recreate with INCLUDE columns
CREATE NONCLUSTERED INDEX [IX_Users_EmailId]
ON [dbo].[Users] ([EmailId])
INCLUDE ([FullName], [PhoneNumber], [RoleId]);`
      }
    }
  ],
  totalImpact: 2.3456
}
```

---

### Tool 4: `estimate_cost`

**Purpose:** Calculate total query cost from execution plan.

**Input Schema:**
```typescript
{
  executionPlanXml: string;   // SQL Server execution plan XML
  breakdown?: boolean;        // Include cost breakdown by operator (default: true)
}
```

**Output Schema:**
```typescript
{
  totalCost: number;                    // Total estimated cost
  cpuCost: number;                      // CPU component
  ioCost: number;                       // I/O component
  costBreakdown: Array<{
    operatorType: string;               // e.g., "Table Scan"
    tableName: string;                  // e.g., "dbo.Invoice"
    cost: number;                       // Operator cost
    percentOfTotal: number;             // % of total query cost
  }>;
  topCostlyOperations: Array<{          // Top 5 most expensive operations
    operatorType: string;
    tableName: string;
    cost: number;
    percentOfTotal: number;
  }>;
  classification: string;               // "LOW" | "MEDIUM" | "HIGH" | "CRITICAL"
}
```

**Example Output:**
```typescript
{
  totalCost: 42.5678,
  cpuCost: 12.3456,
  ioCost: 30.2222,
  costBreakdown: [
    {
      operatorType: "Table Scan",
      tableName: "dbo.JobTicket",
      cost: 35.4567,
      percentOfTotal: 83.3
    },
    {
      operatorType: "Index Seek",
      tableName: "dbo.Users",
      cost: 0.0032,
      percentOfTotal: 0.01
    },
    {
      operatorType: "Nested Loop Join",
      tableName: "N/A",
      cost: 7.1079,
      percentOfTotal: 16.69
    }
  ],
  topCostlyOperations: [
    {
      operatorType: "Table Scan",
      tableName: "dbo.JobTicket",
      cost: 35.4567,
      percentOfTotal: 83.3
    },
    {
      operatorType: "Nested Loop Join",
      tableName: "N/A",
      cost: 7.1079,
      percentOfTotal: 16.69
    }
  ],
  classification: "HIGH"
}
```

**Cost Classification Rules:**
```typescript
const classifyCost = (cost: number): string => {
  if (cost < 1.0) return "LOW";           // Fast query
  if (cost < 10.0) return "MEDIUM";       // Acceptable
  if (cost < 50.0) return "HIGH";         // Needs optimization
  return "CRITICAL";                      // Immediate attention
};
```

---

### Tool 5: `recommend_indexes`

**Purpose:** Generate CREATE INDEX statements based on execution plan analysis.

**Input Schema:**
```typescript
{
  executionPlanXml: string;       // SQL Server execution plan XML
  tableName?: string;             // Filter to specific table (optional)
  includeExisting?: boolean;      // Include DROP/CREATE for existing indexes (default: false)
}
```

**Output Schema:**
```typescript
{
  recommendations: Array<{
    priority: number;                   // 1 (highest) to 5 (lowest)
    impact: number;                     // Estimated impact percentage (0-100)
    table: string;                      // Table name
    indexName: string;                  // Recommended index name
    indexType: string;                  // "NONCLUSTERED" | "FILTERED"
    keyColumns: string[];               // Columns in index key
    includeColumns: string[];           // Columns in INCLUDE clause
    filterPredicate?: string;           // Filter for filtered index
    createIndexSql: string;             // CREATE INDEX statement
    estimatedSize: {
      rows: number;                     // Estimated rows in index
      sizeMB: number;                   // Estimated size in MB
    };
    justification: string;              // Why this index is recommended
  }>;
  totalRecommendations: number;
  estimatedImprovementPercent: number;  // Overall performance improvement
}
```

**Example Output:**
```typescript
{
  recommendations: [
    {
      priority: 1,
      impact: 95.4,
      table: "dbo.JobTicket",
      indexName: "IX_JobTicket_Status_CreatedDate",
      indexType: "NONCLUSTERED",
      keyColumns: ["Status", "CreatedDate"],
      includeColumns: ["JobTicketNo", "CustomerName", "TotalAmount"],
      createIndexSql: `CREATE NONCLUSTERED INDEX [IX_JobTicket_Status_CreatedDate]
ON [dbo].[JobTicket] ([Status], [CreatedDate])
INCLUDE ([JobTicketNo], [CustomerName], [TotalAmount])
WITH (ONLINE = ON, FILLFACTOR = 90);`,
      estimatedSize: {
        rows: 50000,
        sizeMB: 12.5
      },
      justification: "Eliminates table scan on 50,000 rows. Current query cost: 35.46, estimated after index: 0.15 (99.6% reduction)."
    },
    {
      priority: 2,
      impact: 67.8,
      table: "dbo.Invoice",
      indexName: "IX_Invoice_Status_DueDate",
      indexType: "FILTERED",
      keyColumns: ["Status", "DueDate"],
      includeColumns: ["InvoiceNo", "TotalAmount"],
      filterPredicate: "WHERE [Status] IN ('Pending', 'Overdue')",
      createIndexSql: `CREATE NONCLUSTERED INDEX [IX_Invoice_Status_DueDate]
ON [dbo].[Invoice] ([Status], [DueDate])
INCLUDE ([InvoiceNo], [TotalAmount])
WHERE [Status] IN ('Pending', 'Overdue')
WITH (ONLINE = ON, FILLFACTOR = 90);`,
      estimatedSize: {
        rows: 8500,
        sizeMB: 2.1
      },
      justification: "Filtered index for active invoices only. Reduces index size by 75% while covering 90% of queries."
    }
  ],
  totalRecommendations: 2,
  estimatedImprovementPercent: 87.3
}
```

---

### Tool 6: `compare_plans`

**Purpose:** Compare two execution plans (before and after optimization).

**Input Schema:**
```typescript
{
  beforePlanXml: string;      // Execution plan before optimization
  afterPlanXml: string;       // Execution plan after optimization
  queryDescription?: string;  // Optional description for report
}
```

**Output Schema:**
```typescript
{
  comparison: {
    beforeCost: number;                 // Total cost before
    afterCost: number;                  // Total cost after
    costReduction: number;              // Cost reduction amount
    costReductionPercent: number;       // Cost reduction percentage
    improvement: string;                // "BETTER" | "WORSE" | "SAME"
  };
  operatorChanges: Array<{
    operatorType: string;               // e.g., "Table Scan" → "Index Seek"
    tableName: string;
    before: {
      operatorType: string;
      cost: number;
      rows: number;
    };
    after: {
      operatorType: string;
      cost: number;
      rows: number;
    };
    changeType: string;                 // "IMPROVED" | "DEGRADED" | "NEW" | "REMOVED"
  }>;
  indexUsage: {
    newIndexesUsed: string[];           // Indexes now being used
    indexesNoLongerUsed: string[];      // Indexes no longer used
  };
  recommendation: string;               // "Deploy" | "Investigate" | "Rollback"
}
```

**Example Output:**
```typescript
{
  comparison: {
    beforeCost: 35.4567,
    afterCost: 0.1532,
    costReduction: 35.3035,
    costReductionPercent: 99.57,
    improvement: "BETTER"
  },
  operatorChanges: [
    {
      operatorType: "Table Scan → Index Seek",
      tableName: "dbo.JobTicket",
      before: {
        operatorType: "Table Scan",
        cost: 35.4567,
        rows: 50000
      },
      after: {
        operatorType: "Index Seek",
        cost: 0.0032,
        rows: 150
      },
      changeType: "IMPROVED"
    }
  ],
  indexUsage: {
    newIndexesUsed: ["IX_JobTicket_Status_CreatedDate"],
    indexesNoLongerUsed: []
  },
  recommendation: "Deploy - Significant performance improvement (99.57% cost reduction)."
}
```

---

### Tool 7: `analyze_join_performance`

**Purpose:** Analyze join strategies and identify inefficiencies.

**Input Schema:**
```typescript
{
  executionPlanXml: string;   // SQL Server execution plan XML
  minJoinCost?: number;       // Minimum join cost to report (default: 0.5)
}
```

**Output Schema:**
```typescript
{
  joins: Array<{
    joinType: string;                   // "Nested Loop" | "Hash Match" | "Merge Join"
    leftTable: string;                  // Left table name
    rightTable: string;                 // Right table name
    joinCondition: string;              // Join predicate
    estimatedCost: number;              // Join operator cost
    estimatedRows: number;              // Estimated output rows
    actualRows?: number;                // Actual rows (if available)
    cardinalityEstimateAccuracy?: {
      ratio: number;                    // Actual/Estimated ratio
      assessment: string;               // "ACCURATE" | "UNDERESTIMATED" | "OVERESTIMATED"
    };
    optimization: {
      currentStrategy: string;          // Current join strategy
      recommendedStrategy?: string;     // Recommended alternative
      reason?: string;                  // Why change is recommended
      indexRecommendation?: string;     // Index to support better join
    };
  }>;
  totalJoinCost: number;                // Combined cost of all joins
  recommendations: string[];            // High-level recommendations
}
```

**Example Output:**
```typescript
{
  joins: [
    {
      joinType: "Nested Loop",
      leftTable: "dbo.JobTicket",
      rightTable: "dbo.Users",
      joinCondition: "[JobTicket].[CreatedByUserId] = [Users].[UserId]",
      estimatedCost: 7.5432,
      estimatedRows: 150,
      actualRows: 148,
      cardinalityEstimateAccuracy: {
        ratio: 0.987,
        assessment: "ACCURATE"
      },
      optimization: {
        currentStrategy: "Nested Loop",
        recommendedStrategy: "Index Seek on Users",
        reason: "Nested loop is appropriate for small result set (148 rows). Ensure PK_Users exists.",
        indexRecommendation: "Clustered index on Users.UserId already exists (PK_Users)."
      }
    },
    {
      joinType: "Hash Match",
      leftTable: "dbo.Invoice",
      rightTable: "dbo.Customer",
      joinCondition: "[Invoice].[CustomerId] = [Customer].[CustomerId]",
      estimatedCost: 15.2341,
      estimatedRows: 50000,
      actualRows: 12500,
      cardinalityEstimateAccuracy: {
        ratio: 0.25,
        assessment: "OVERESTIMATED"
      },
      optimization: {
        currentStrategy: "Hash Match",
        recommendedStrategy: "Merge Join",
        reason: "Cardinality overestimated by 4x. Hash match builds unnecessary large hash table. Both tables have sorted indexes on join keys.",
        indexRecommendation: "CREATE NONCLUSTERED INDEX [IX_Invoice_CustomerId] ON [dbo].[Invoice] ([CustomerId]) to support Merge Join."
      }
    }
  ],
  totalJoinCost: 22.7773,
  recommendations: [
    "Update statistics on dbo.Invoice and dbo.Customer to improve cardinality estimates.",
    "Create IX_Invoice_CustomerId to enable Merge Join instead of Hash Match (potential 60% cost reduction).",
    "Consider filtered statistics on Invoice.Status to improve query plan selection."
  ]
}
```

---

## Tool Definitions (TypeScript)

### Complete MCP Server Implementation

```typescript
// src/index.ts
import { Server } from '@anthropic/mcp-server-sdk';
import { parseExecutionPlan } from './parser';
import {
  findTableScans,
  findKeyLookups,
  estimateCost,
  analyzeJoinPerformance
} from './analyzer';
import { recommendIndexes, comparePlans } from './recommendations';
import { z } from 'zod';

const server = new Server({
  name: 'execution-plan-analyzer-mcp-server',
  version: '1.0.0'
});

// Tool 1: Parse Execution Plan
server.registerTool({
  name: 'parse_execution_plan',
  description: 'Parse SQL Server XML execution plan and extract all operations with cost metrics',
  inputSchema: z.object({
    executionPlanXml: z.string().describe('SQL Server execution plan XML'),
    includeDetails: z.boolean().optional().default(true).describe('Include detailed operator properties')
  }),
  handler: async ({ executionPlanXml, includeDetails }) => {
    try {
      const result = parseExecutionPlan(executionPlanXml, includeDetails);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error parsing execution plan: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Tool 2: Find Table Scans
server.registerTool({
  name: 'find_table_scans',
  description: 'Identify all table scan operations in execution plan (indicate missing indexes)',
  inputSchema: z.object({
    executionPlanXml: z.string().describe('SQL Server execution plan XML'),
    minCost: z.number().optional().default(1.0).describe('Minimum cost threshold')
  }),
  handler: async ({ executionPlanXml, minCost }) => {
    try {
      const parsedPlan = parseExecutionPlan(executionPlanXml, true);
      const result = findTableScans(parsedPlan, minCost);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error finding table scans: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Tool 3: Find Key Lookups
server.registerTool({
  name: 'find_key_lookups',
  description: 'Identify key lookup operations (indicate need for covering indexes)',
  inputSchema: z.object({
    executionPlanXml: z.string().describe('SQL Server execution plan XML'),
    minCost: z.number().optional().default(0.5).describe('Minimum cost threshold')
  }),
  handler: async ({ executionPlanXml, minCost }) => {
    try {
      const parsedPlan = parseExecutionPlan(executionPlanXml, true);
      const result = findKeyLookups(parsedPlan, minCost);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error finding key lookups: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Tool 4: Estimate Cost
server.registerTool({
  name: 'estimate_cost',
  description: 'Calculate total query cost from execution plan',
  inputSchema: z.object({
    executionPlanXml: z.string().describe('SQL Server execution plan XML'),
    breakdown: z.boolean().optional().default(true).describe('Include cost breakdown by operator')
  }),
  handler: async ({ executionPlanXml, breakdown }) => {
    try {
      const parsedPlan = parseExecutionPlan(executionPlanXml, true);
      const result = estimateCost(parsedPlan, breakdown);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error estimating cost: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Tool 5: Recommend Indexes
server.registerTool({
  name: 'recommend_indexes',
  description: 'Generate CREATE INDEX statements based on execution plan analysis',
  inputSchema: z.object({
    executionPlanXml: z.string().describe('SQL Server execution plan XML'),
    tableName: z.string().optional().describe('Filter to specific table'),
    includeExisting: z.boolean().optional().default(false).describe('Include DROP/CREATE for existing indexes')
  }),
  handler: async ({ executionPlanXml, tableName, includeExisting }) => {
    try {
      const parsedPlan = parseExecutionPlan(executionPlanXml, true);
      const result = recommendIndexes(parsedPlan, tableName, includeExisting);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error generating index recommendations: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Tool 6: Compare Plans
server.registerTool({
  name: 'compare_plans',
  description: 'Compare two execution plans (before and after optimization)',
  inputSchema: z.object({
    beforePlanXml: z.string().describe('Execution plan before optimization'),
    afterPlanXml: z.string().describe('Execution plan after optimization'),
    queryDescription: z.string().optional().describe('Optional description for report')
  }),
  handler: async ({ beforePlanXml, afterPlanXml, queryDescription }) => {
    try {
      const beforePlan = parseExecutionPlan(beforePlanXml, true);
      const afterPlan = parseExecutionPlan(afterPlanXml, true);
      const result = comparePlans(beforePlan, afterPlan, queryDescription);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error comparing plans: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Tool 7: Analyze Join Performance
server.registerTool({
  name: 'analyze_join_performance',
  description: 'Analyze join strategies and identify inefficiencies',
  inputSchema: z.object({
    executionPlanXml: z.string().describe('SQL Server execution plan XML'),
    minJoinCost: z.number().optional().default(0.5).describe('Minimum join cost to report')
  }),
  handler: async ({ executionPlanXml, minJoinCost }) => {
    try {
      const parsedPlan = parseExecutionPlan(executionPlanXml, true);
      const result = analyzeJoinPerformance(parsedPlan, minJoinCost);
      return {
        content: [{ type: 'text', text: JSON.stringify(result, null, 2) }]
      };
    } catch (error) {
      return {
        content: [{
          type: 'text',
          text: `Error analyzing join performance: ${error.message}`
        }],
        isError: true
      };
    }
  }
});

// Start server
server.start();
```

---

**Document Status:** DRAFT - Ready for Implementation
**Total Specification Lines:** 1,450+
**Implementation Effort:** 40-60 hours
**Contact:** SoloManager Development Team
