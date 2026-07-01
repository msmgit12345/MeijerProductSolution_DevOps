# Meijer Product Information Solution

This solution implements the Meijer take-home assessment with a .NET 8 Web API and a .NET 8 MAUI Android app.

## Included features

- ASP.NET Core 8 Product API
- Swagger/OpenAPI documentation
- .NET 8 MAUI Android mobile app
- MVVM structure
- Product list screen
- Product detail screen
- Add to list / share functionality
- Location-based city lookup
- Loading indicators and error states in the mobile app
- API-side in-memory caching for product list
- JSON sample-data provider for local testing and unit tests
- SQL Server provider for production-ready persistence
- Secure configuration approach for database credentials
- Docker and Kubernetes files
- xUnit unit tests for JSON repository, SQL repository, and product service caching

The API uses the sample JSON files already included in the project:

```text
ProductInfo.Api/Data/products.json
ProductInfo.Api/Data/product-details.json
```

---

## Solution structure

```text
MeijerProductSolution_Official/
  MeijerProductSolution.sln
  NuGet.Config
  .gitignore
  .env.example
  docker-compose.yml

  ProductInfo.Api/
    Program.cs
    appsettings.json
    appsettings.Development.json
    Data/
      products.json
      product-details.json
      ProductDbContext.cs
    Dtos/
    Models/
    Repositories/
      IProductRepository.cs
      JsonProductRepository.cs
      SqlProductRepository.cs
    Services/
      IProductService.cs
      ProductService.cs
      JsonSeedDataService.cs

  ProductInfo.Mobile/
    App.xaml
    AppShell.xaml
    MauiProgram.cs
    Platforms/Android/
      MainActivity.cs
      MainApplication.cs
      AndroidManifest.xml
    Models/
    Services/
    ViewModels/
    Views/

  ProductInfo.Api.Tests/
    JsonProductRepositoryTests.cs
    SqlProductRepositoryTests.cs
    ProductServiceTests.cs

  deploy/k8s/
```

---

## Prerequisites

- Visual Studio 2022
- .NET 8 SDK
- .NET MAUI workload
- Android emulator
- Docker Desktop, optional
- Kubernetes, optional

Check MAUI workload:

```cmd
dotnet workload list
```

Install MAUI workload if missing:

```cmd
dotnet workload install maui
```

---

## Data provider switching

The API can switch between sample JSON files and SQL Server using configuration.

### JSON mode for local testing

Default mode is JSON:

```json
{
  "DataSource": {
    "Provider": "Json",
    "AutoMigrate": false
  }
}
```

Run API:

```cmd
dotnet run --project ProductInfo.Api
```

Swagger:

```text
http://localhost:5000/swagger
```

Endpoints:

```http
GET http://localhost:5000/api/products
GET http://localhost:5000/api/products/0
GET http://localhost:5000/health
```

### SQL Server mode for production-ready persistence

Set provider to SQL Server:

```json
{
  "DataSource": {
    "Provider": "SqlServer",
    "AutoMigrate": true
  }
}
```

The API then uses:

```text
ProductDbContext
SqlProductRepository
JsonSeedDataService
```

`JsonSeedDataService` seeds the database from `product-details.json` when the product table is empty.

---

## Safe database credential configuration

Do **not** store real database usernames or passwords in `appsettings.json`.

`appsettings.json` intentionally contains an empty connection string:

```json
"ConnectionStrings": {
  "ProductDb": ""
}
```

### Local development: use .NET user-secrets

From the solution root:

```cmd
dotnet user-secrets init --project ProductInfo.Api
```

Set the database connection string safely outside source control:

```cmd
dotnet user-secrets set "ConnectionStrings:ProductDb" "Server=localhost,1433;Database=ProductInfoDb;User Id=sa;Password=<your-local-password>;TrustServerCertificate=True;MultipleActiveResultSets=True" --project ProductInfo.Api
```

Switch local provider to SQL Server:

```cmd
dotnet user-secrets set "DataSource:Provider" "SqlServer" --project ProductInfo.Api
```

Optional:

```cmd
dotnet user-secrets set "DataSource:AutoMigrate" "true" --project ProductInfo.Api
```

### Docker: use `.env`

Copy:

```cmd
copy .env.example .env
```

Edit `.env` locally. Do not commit `.env`.

### Kubernetes: use real secrets at deploy time

Do not commit production secrets to Kubernetes YAML. Create the secret at deployment time:

```cmd
kubectl create secret generic sqlserver-secret ^
  -n productinfo ^
  --from-literal=SA_PASSWORD="<strong-password>" ^
  --from-literal=ConnectionStrings__ProductDb="Server=sqlserver,1433;Database=ProductInfoDb;User Id=sa;Password=<strong-password>;TrustServerCertificate=True;MultipleActiveResultSets=True"
```

For real production, prefer Azure Key Vault, AWS Secrets Manager, HashiCorp Vault, External Secrets Operator, sealed-secrets, or CI/CD secret injection.

---

## Entity Framework commands

Install EF tool if needed:

```cmd
dotnet tool install --global dotnet-ef
```

Create migration:

```cmd
dotnet ef migrations add InitialCreate --project ProductInfo.Api
```

Update database:

```cmd
dotnet ef database update --project ProductInfo.Api
```

---

## Run unit tests

The unit tests use sample JSON data and in-memory test data. No real SQL Server credentials are required.

```cmd
dotnet test
```

Included tests:

- `JsonProductRepositoryTests` verifies loading sample JSON files.
- `SqlProductRepositoryTests` verifies SQL repository behavior using EF Core InMemory provider.
- `ProductServiceTests` verifies product list caching and detail lookup delegation.

---

## Run the MAUI Android app

1. Start the API first:

   ```cmd
   dotnet run --project ProductInfo.Api
   ```

2. Open `MeijerProductSolution.sln` in Visual Studio.
3. Right-click `ProductInfo.Mobile` → **Set as Startup Project**.
4. Start an Android emulator from **Tools → Android → Android Device Manager**.
5. Select the emulator in the Visual Studio run target dropdown.
6. Press **F5**.

The Android emulator uses this API base URL:

```text
http://10.0.2.2:5000
```

Windows/local uses:

```text
http://localhost:5000
```

If Visual Studio deploys but does not launch the app automatically:

```powershell
cd "C:\Program Files (x86)\Android\android-sdk\platform-tools"
.\adb.exe shell monkey -p com.companyname.productinfo -c android.intent.category.LAUNCHER 1
```

---

## Visual Studio launcher activity

`ProductInfo.Mobile/Platforms/Android/MainActivity.cs` is configured as the launcher:

```csharp
using Android.App;
using Android.Content.PM;
using Microsoft.Maui;

namespace ProductInfo.Mobile;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges =
        ConfigChanges.ScreenSize |
        ConfigChanges.Orientation |
        ConfigChanges.UiMode |
        ConfigChanges.ScreenLayout |
        ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
}
```

If the old app is cached on the emulator:

```powershell
cd "C:\Program Files (x86)\Android\android-sdk\platform-tools"
.\adb.exe uninstall com.companyname.productinfo
```

Then clean, rebuild, and deploy again.

---

## Docker: API with JSON data

```cmd
docker compose up --build productinfo-api
```

Swagger:

```text
http://localhost:5000/swagger
```

Stop:

```cmd
docker compose down
```

---

## Docker: API with SQL Server

Create `.env` first:

```cmd
copy .env.example .env
```

Edit `.env`, then run:

```cmd
docker compose --profile sql up --build
```

Swagger:

```text
http://localhost:5001/swagger
```

Stop containers but keep SQL data:

```cmd
docker compose --profile sql down
```

Stop and remove SQL volume:

```cmd
docker compose --profile sql down -v
```

---

## Kubernetes with JSON data

Build the image:

```cmd
docker build -f ProductInfo.Api/Dockerfile -t productinfo-api:latest .
```

Apply resources:

```cmd
kubectl apply -f deploy/k8s/namespace.yaml
kubectl apply -f deploy/k8s/api-configmap.yaml
kubectl apply -f deploy/k8s/api-deployment.yaml
kubectl apply -f deploy/k8s/api-service.yaml
kubectl apply -f deploy/k8s/api-nodeport-service.yaml
kubectl apply -f deploy/k8s/api-hpa.yaml
```

Port-forward:

```cmd
kubectl port-forward svc/productinfo-api 5000:5000 -n productinfo
```

Open:

```text
http://localhost:5000/swagger
```

---

## Kubernetes with SQL Server

For local demo only, apply the placeholder SQL secret after replacing values, or create it with `kubectl create secret` as shown above.

```cmd
kubectl apply -f deploy/k8s/namespace.yaml
kubectl apply -f deploy/k8s/sqlserver-secret.yaml
kubectl apply -f deploy/k8s/sqlserver-deployment.yaml
kubectl apply -f deploy/k8s/sqlserver-service.yaml
kubectl apply -f deploy/k8s/api-configmap-sqlserver.yaml
kubectl apply -f deploy/k8s/api-deployment.yaml
kubectl apply -f deploy/k8s/api-service.yaml
```

Restart API pods:

```cmd
kubectl rollout restart deployment/productinfo-api -n productinfo
```

---

## Screenshots

Screenshots are stored here:

```text
docs/screenshots/swagger.png
docs/screenshots/product-list.png
docs/screenshots/product-detail.png
```

---

## Troubleshooting

### API works in browser but emulator cannot load products

Use emulator host alias:

```text
http://10.0.2.2:5000
```


### App deployed but does not open

Launch manually:

```powershell
cd "C:\Program Files (x86)\Android\android-sdk\platform-tools"
.\adb.exe shell monkey -p com.companyname.productinfo -c android.intent.category.LAUNCHER 1
```
