namespace FirstAlly.TransactionManager.Application.ExternalServices;
public partial interface IInfoBipService
{
    Task<InfoBipResponse> SendSms(InfoBipRequest myRequest);
}
