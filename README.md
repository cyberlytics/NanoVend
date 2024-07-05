# BCN-2024-SS-TeamGruen-NanoVend

NanoVend consists of three separately developed C# APIs which are all in this repository. The APIs are:

- **OrderProcessingAPI**: Handles order management including shopping cart functionalities, order processing, and shipping services.
- **CatalogAPI**: Manages product catalog including product search, updates, and interactions with the CRM system.
- **CRM-API**: Manages customer relationship aspects, including customer data and interactions.

## Getting started

### Prerequisites
- .NET 8.0 SDK or later
- IDE such as Visual Studio or JetBrains Rider

### Installation
- Clone the repository
- Navigate to the respective project directores and restore dependencies (via ```dotnet restore```)

### Running the application
- To run the APIs locally, navigate to the respective project directory and use ```dotnet run``` to run the application

### Running the tests
- Navigate to the test project directory and run the tests using ```dotnet test```

### Configuration
- Configuration settings are managed through the ```appsettings.json``` files located in each APIs root directory. Adjust the settings as needed for your development and production environment.

### Contributing
- Fork the repository
- Create a feature branch ```git checkout -b feature-branch```
- Commit your changes ```git commit -m 'feature'```
- Push your changes ```git push origin feature-branch```
- Open a pull request

### License
This project is licensed under the MIT License. See the ```LICENSE``` file for details.