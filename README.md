# 📦 Stock Transfer API (.NET Web API)

A **Stock Transfer API** built using **ASP.NET Web API, ADO.NET, SQL Server, and JSON-based request parsing (JObject/JArray)**.

This API allows transferring stock **from one warehouse to another warehouse** while maintaining **ledger entries and audit fields (CreatedBy, CreatedAt)**.

---

# 🚀 Features

✔ Transfer stock between warehouses
✔ Supports **multiple products in a single transfer**
✔ Supports **multiple taxes per product**
✔ Uses **SQL Transactions** to maintain data consistency
✔ Uses **dynamic JSON parsing (JObject / JArray)**
✔ Maintains **audit fields**

```
CreatedBy
CreatedAt
```

✔ Automatically generates **SRL numbers**

---

# 🧠 API Endpoint

```
POST /api/StockTransfer/SaveTransfer
```

---

# 📥 Sample JSON Request

```json
{
  "StockTransfer_data": [
    {
      "TXN_TYPE": "ST",
      "ROW_NO": 1,
      "Transfer_No": "TR001",
      "Transfer_Date": "2026-03-13",
      "From_Warehouse": "WH1",
      "To_Warehouse": "WH2",
      "Narration": "Stock Transfer",
      "Created_By": "Admin",
      "Products": [
        {
          "Product_Code": "PRD001",
          "Qty": 10,
          "Rate": 100,
          "Unit": "PCS",
          "Amount": 1000,
          "Taxes": [
            {
              "Tax_Type": "CGST",
              "Tax_Perc": 9,
              "Tax_Amount": 90
            },
            {
              "Tax_Type": "SGST",
              "Tax_Perc": 9,
              "Tax_Amount": 90
            }
          ]
        }
      ]
    }
  ]
}
```

---

# 🧱 Database Table

## StockLedger

```sql
CREATE TABLE StockLedger
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Srl VARCHAR(50),

    ItemCode VARCHAR(50),

    Warehouse VARCHAR(50),

    Qty DECIMAL(18,2),

    Rate DECIMAL(18,2),

    Amount DECIMAL(18,2),

    TranType VARCHAR(50),

    CreatedBy VARCHAR(50),

    CreatedAt DATETIME
)
```

---

# 📊 SQL Query To View Latest Transfers

```sql
SELECT TOP 10 *
FROM StockLedger
ORDER BY CreatedAt DESC
```

---

# 📸 Output Example

Below is the result after running the API and executing the query above.

![StockLedger Output](./assets/stock-ledger-output.png)

Example records:

| Id | Srl    | ItemCode | Warehouse | Qty | Rate | Amount | TranType     |
| -- | ------ | -------- | --------- | --- | ---- | ------ | ------------ |
| 1  | ST0001 | PRD001   | WH1       | -10 | 100  | 1000   | TRANSFER_OUT |
| 2  | ST0001 | PRD001   | WH2       | 10  | 100  | 1000   | TRANSFER_IN  |
| 3  | ST0002 | PRD002   | WH1       | -5  | 200  | 1000   | TRANSFER_OUT |
| 4  | ST0002 | PRD002   | WH2       | 5   | 200  | 1000   | TRANSFER_IN  |

---

# 🧩 Models Used

## StockTransferRootModel

```csharp
public class StockTransferRootModel
{
    public List<StockTransferModel> StockTransfer_data { get; set; }
}
```

---

## StockTransferModel

```csharp
public class StockTransferModel
{
    public string TXN_TYPE { get; set; }
    public int ROW_NO { get; set; }
    public string Transfer_No { get; set; }
    public DateTime Transfer_Date { get; set; }
    public string From_Warehouse { get; set; }
    public string To_Warehouse { get; set; }
    public string Narration { get; set; }
    public string Created_By { get; set; }

    public List<ProductModel> Products { get; set; }
}
```

---

## ProductModel

```csharp
public class ProductModel
{
    public string Product_Code { get; set; }
    public decimal Qty { get; set; }
    public decimal Rate { get; set; }
    public string Unit { get; set; }
    public decimal Amount { get; set; }

    public List<TaxModel> Taxes { get; set; }
}
```

---

## TaxModel

```csharp
public class TaxModel
{
    public string Tax_Type { get; set; }
    public decimal Tax_Perc { get; set; }
    public decimal Tax_Amount { get; set; }
}
```

---

# ⚙ Controller Logic

The API performs the following steps:

```
Client Request (JSON)
        ↓
Controller receives JObject
        ↓
Loop StockTransfer_data
        ↓
Loop Products
        ↓
Loop Taxes
        ↓
Insert STOCK OUT (From Warehouse)
        ↓
Insert STOCK IN (To Warehouse)
        ↓
Commit SQL Transaction
```

---

# 🗂 Project Structure

```
StockTransferAPI
│
├── Controllers
│     └── StockTransferController.cs
│
├── Models
│     ├── StockTransferModel.cs
│     ├── ProductModel.cs
│     └── TaxModel.cs
│
├── SQL
│     └── StockLedger.sql
│
└── README.md
```

---

# 🧑‍💻 Tech Stack

```
ASP.NET Web API
ADO.NET
SQL Server
Newtonsoft JSON
```

---

# 🧑‍💻 Author

**Adarsh Vishwakarma**

.NET Developer
Backend Development | API Design | SQL Server

---

# ⭐ If you like this project

Give the repository a **star ⭐ on GitHub**
