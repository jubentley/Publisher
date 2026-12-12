# Publisher

## Why?
Publish function not working within Visual Studio for .Net Core 10+

## Intro
Application to store details for an arbitrary number of sites and call Web Deploy CLI by pressing a button. <br/>
VS Web Deploy Publish not functioning in .Net 10+. .Net Core 8,9,10,11.

## Situation
I have always published websites and services in all versions of .Net Core and Framework using Visual Studio inbuilt Publish/Web Deploy to a remote IIS Windows Web Server. I have delved deeply into this and there simply seems to be an error in Net 10+ and all it does is return an error ERROR_USER_NOT_ADMIN. I have tried ADMIN, rebuilding from scratch in .slnx, publishing a wholly unedited new project, everything I (and AI) can think of. It builds fine (the sites), no issue, works no problem, will publish no problem simply if any version of .Net Core is selected thats not .Net Core 10+, even in VS26. As strange as it sounds my research suggests its related to having a % symbol in my password.
## Solution
I have learned that Web Deploy inbuilt VS Publish and Web Deploy CLI are separately developed services. In addition to the previous paragraph CLI also works, no problem. Therefore instead of manually using the CLI in VS or CMD/PS I decided to create a ease-of-use application where I can load the publish strings of all sites I have and simply have a utility to select and publish en masse.
## Use
Replicate the strings in the array <em>private static string[,] location</em> of your sites only, the program is designed to adjust and work from there, no other edits necessary.
```C#
        private static string[,] location = {
        {
            @"E:\WEB\justinbentley.dev\justinbentley.dev",    // .csproj directory
            @"justinbentley.dev.csproj",                      // .csproj name
            "IISProfile1"                                     // web deploy publish profile name
        },{
            @"E:\WEB\justinbentley.dev\justinbentley.dev",    // .csproj directory
```
Has been tested on .Net Core 8, 10 and 11. Will not work with .Net Framework.
## Pics
![og-image](PublisherSerial.PNG)
<i>Publisher running normally</i><br/><br/>
![og-image](PublisherError.PNG)
<i>Picture provided to indicate errors will be displayed properly</i>
