# Admin Portal Product & Category Management

## Pages

| Page | Path | Description |
| --- | --- | --- |
| Categories Index | `/Categories/Index` | Create and update product categories. |
| Products Index | `/Products/Index` | View and filter products by category. |
| Create Product | `/Products/Create` | Add a new product (SKU, price, metadata). |
| Edit Product | `/Products/Edit/{id}` | Modify existing product details and pricing. |
| Import Products | `/Products/Import` | Upload CSV to bulk create/update products. |

## CSV Format

```
sku,name,category,price,description
CF-003,Latte Deluxe,Beverages,68000,Smooth latte with extra shot
BK-010,Almond Croissant,Bakery,42000,Fresh baked almond croissant
```

## Manual Test Checklist

1. Add a category and confirm it appears in the list.
2. Create a new product using the category; verify it appears on the products page.
3. Edit the product and confirm price change reflects in the list and via API (`GET /api/products/{id}`).
4. Upload a CSV file to change prices and add new SKUs; check for success banner and API data.
5. Navigate to `/Products/Edit/{id}` and confirm category dropdown shows all categories.
6. Optionally query `/api/products/{id}/price-history` to confirm changes were recorded.

Automated UI coverage to follow in future tasks.
