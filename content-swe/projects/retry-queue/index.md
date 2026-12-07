---
title: API Retry queue
slug: retry-queue
tagline: Makes failed API calls recoverable on an unreliable network using a queue system.
roles:
  - Fullstack developer
team: solo
engine: C# and .NET
context: Shanikala, a commerce platform in Tehran
type: solo
size: mini
year: 2021
order: 5
tags:
  - C#
  - .NET
  - SQL Server
highlights:
  - Failed API calls were recovered instead of lost on unstable national network infrastructure
  - Deployed for a site with about 100 daily visitors
---

## Problem

The commerce platform called external APIs over unstable national network infrastructure. A failed call meant a lost order.

## Approach

When an API call failed, it was stored in a database table and retried after a short delay until delivery succeeded. It was developed as a non-destructive plugin that left the original open-source project intact, so the project could be fully upgraded without any trouble.

## What I learned

RESTful API development using Postman and JSON. Plugin creation for open-source projects. Building on top of an existing framework. Queue systems with retry functions.
