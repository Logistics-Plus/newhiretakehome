# Public Test Order and Product API 

## Setup

* Install git https://git-scm.com/downloads

* Install the .Net Core SDK (latest 6.x Version) https://dotnet.microsoft.com/en-us/download/dotnet/6.0

* Install Visual Studio Code https://visualstudio.microsoft.com/

* Accept the invitation to the OrderTestApi Repository on BitBucket (should be in your email; may require you to create a bitbucket account if you havent already).

* Go to the repository in bitbucket and click ```clone``` in the top right. click ```clone in VS Code```. this should open VS Code with a prompt on where to save it.

* On Mac you will need to install an extension in VS Code with the extension ID ```Trottero.dotnetwatchattach```

* In VS Code, Hit ```F5``` to run the project or go to the ```Run and Debug``` side bar option and click the green play button near the top.

# Level 1 -- [required] Implement 2 controllers and 2 repositories

## Goal

Implement *two* existing controllers that allow you to create and view orders and products. Each controller has *three* unimplemented endpoints one for **creating an entity**, one for **getting an entity by id**, and one for **listing all existing entities**. Further, you will need to implement the methods in the provided orders and products repositories. Each endpoint should utilize the *necessary* repository methods. Upon starting the program it will bring you to a *Swagger test UI* that will allow you to write requests and view the APIs responses. In order to test your work we have provided a temporary database using *Entity Framework Core* and *SQLite* NuGet packages thats will wipe the data you write each time you start the program.

### Hints

* Use the documentation! https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-6.0

* Make sure to look at the example (get products endpoint in the product controller) and the models provided to you

* while you only need to modify the repository and controller classes you can make as many classes as you feel is necessary

* start with one domain (ie. products) and build out its repository and controller methods

* feel free to utilize any NuGet packages that could assist with validation, mapping, etc... some useful ones are already included by microsoft (ie. Linq)

### Models

You will notice there are 3 types of models for each entity domain in the project:

* Requests - sent to the API as a request body ```Models/Requests/```

* Stores - for storage in a database ```Store/Entities/```

* Responses - returned from the API as a response body ```Models/Responses/```

***NOTE: Both controllers must utilize a repository class that implements the provided IRepository interfaces methods. ie. an OrdersRespository class  and a ProductsRepository class***

### Orders Controller Requirements

A group of endpoints related to ***order*** creation and retrieval

* Create Order - Endpoint to create a new ***order***

    * Should return a ***200*** status code and the created ***order*** response model in the body

    * Should return a ***409*** status code when an ***order*** with the supplied ***customer reference*** already exists 

* Get Orders - Endpoint to get a list of existing ***orders***

    * Should return a ***200*** status code and a list of existing ***orders*** response models in the body

    * Should return a ***200*** status code and an ***empty list*** if *none* exist

*  Get Order by ID - Endpoint to get a specified ***order*** by ***id***

    * Should return a ***200*** status code and the specified ***order*** response model in the body

    * Should return a ***404*** status code when the ***order*** does *not* exist

### Products Controller Requirements

A group of endpoints related to ***product*** creation and retrieval

*  Create Product - Endpoint to create a new ***product***

    * Should return a ***200*** status code and the created ***product*** response model in the body

    * Should return a ***409*** status code when a ***product*** with the supplied ***code*** already exists 

*  Get Products - Endpoint to get a list of existing ***products***

    * Should return a ***200*** status code and a list of existing ***products*** response model in the body

    * Should return a ***200*** status code and an ***empty list*** if *none* exist
    
*  Get Product by ID - Endpoint to get a specified ***product*** by ***id***

    * Should return a ***200*** status code and the specified ***product*** response model in the body

    * Should return a ***404*** status code when the ***product*** does *not* exist

# Level 2 -- [optional] Add request validation, some business logic, and mutate some data

## Goal

You may have noticed errors occur when you don't supply some fields in your requests in level 1. The goal of this level is to avoid getting fatal exceptions (500 responses) through validation. First of all we need to make sure that if any required fields on a request object are not supplied you throw a 400 response. Further, You will implement logic that adds a dependency on products inside the creation of an order. Lastly, you will create a some custom business logic to merge any order lines that are for the same product code into one line.

### Request validation requirements
* The order request model validation requires

    * a non-empty value for ```order.customerReference```. return a 400 response with a message indicating the field is required.

    * a non-empty value for each ```order.lines[].productCode```. return a 400 response with a message indicating the field is required.

    * an integer value greater than or equal to ```1``` for each ```orderlines[].productCode```

* The product request model validation requires

    * a non-empty value for ```product.code```. return a 400 response with a message indicating the field is required.

### Business logic validation requirements

* The order creation business logic validation requires
  
    * the product must exist in the database for each ```order.lines[].productCode```. return a 404 response with message containing all non-existent product names

### Input mutation requirements

 * Ensure the ```order.lines[]``` list only contains at most 1 ```orderLine``` item for a specific product code. If more than one item with same code is passed it should be merged into one ```orderLine```.


