# Public Test Order and Product API 

## Setup

* Install git https://git-scm.com/downloads

* Install the .Net Core SDK (latest 6.x Version) https://dotnet.microsoft.com/en-us/download/dotnet/6.0

* Install Visual Studio Code https://visualstudio.microsoft.com/

* Accept the invitation to the OrderTestApi Repository on BitBucket (should be in your email; may require you to create a bitbucket account if you havent already).

* Go to the repository in bitbucket and click ```clone``` in the top right. click ```clone in VS Code```. this should open VS Code with a prompt on where to save it.

* On Mac you will need to install an extension in VS Code with the extension ID ```Trottero.dotnetwatchattach```

* In VS Code, Hit ```F5``` to run the project or go to the ```Run and Debug``` side bar option and click the green play button near the top.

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





