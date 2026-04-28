# ASP Net REST API
Different request methods for user.

## Preview
![Apixer Preview](preview.png)

## Setup
1. Clone this repository by running `git clone https://github.com/khianvictorycalderon/asp-net-rest-api.git`
2. Create an `.env` file that contains:
    ```env
    ALLOWED_ORIGINS=<your-frontend-origins-here>
    ```
    *NOTE: Comma separated, and no trailing slash*
3. Run `dotnet clean` to clean unnecessary things.
4. Run `dotnet run` to test API response.

---

## Prerequisites:
- DotNet

---

## Dependencies & Configuration
The following is a list of installed dependencies and configuration settings used in this project.
You don’t need to install anything manually, as all dependencies are already managed through `project-name.csproj`.
This section is provided for reference only, to give you insight into how the project was set up.

## Dependencies:
- `dotnet add package DotNetEnv`