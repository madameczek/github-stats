# github-stats

This is a minimal API project that demonstrates the use of .NET 10.0 and Azure Key Vault.

## Application Features:  
Connects to github API, handles HTTP requests, and returns JSON responses. It includes basic routing, middleware, and dependency injection.  

## API Endpoints:  
- `GET /repositories/{owner}`: Retrieve statistics for a specific GitHub user's PUBLIC repositories. Calculates example metrics
- `GET /allrepositories/`: Retrieve statistics for a specific GitHub user's PUBLIC and PRIVATE repositories using a personal access token
- `GET /`: Gets the API description as a text
  
### Metrics
Stats include average stargazers, watchers, forks, size, and letter frequency in repository names in alphabetical order. 
The letter frequency is calculated based on the names of the repositories.
So, this is rather a fun.

## AzureKey Vault Integration
The application uses Azure Key Vault to securely store and retrieve sensitive information, such as Github PAT token of a user (my personal token is used). 
The application retrieves the token from Key Vault and uses it to authenticate requests to the GitHub API.

## Rate Limiting
Rate limiting is implemented to prevent abuse and ensure fair usage of the API. The application limits the number of requests that can be made within a specified time window. If the limit is exceeded, the API will Status Code 429, too many requests.