global using System.Net;
global using System.Reflection;
global using System.Text;

global using Ardalis.GuardClauses;
global using AutoMapper;
global using AutoMapper.QueryableExtensions;
global using FluentValidation;
global using MediatR;

global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.Logging;

global using Newtonsoft.Json;

global using FirstAlly.TransactionManager.Domain.Common;
global using FirstAlly.TransactionManager.Application.Common.Behaviours;
global using FirstAlly.TransactionManager.Application.Common.Interfaces;
global using FirstAlly.TransactionManager.Application.ExternalServices;

global using FirstAlly.TransactionManager.Domain.Entities;
global using FirstAlly.TransactionManager.Domain.Events;
