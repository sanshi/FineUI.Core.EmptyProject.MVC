using FineUI.Core.EmptyProject.MVC;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;

namespace FineUI.Core.EmptyProject.MVC.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            if (HttpMethods.IsGet(Request.Method) && context.Result == null)
            {
                // 公共偏好先于单页设置；AJAX 回发继续使用恢复后的页面配置。
                AppPageManagerInitializer.Initialize(PageManager.Instance, Request);
            }
        }

        /// <summary>
        /// 显示通知对话框
        /// </summary>
        /// <param name="message"></param>
        public virtual void ShowNotify(string message)
        {
            ShowNotify(message, MessageBoxKind.Information);
        }

        /// <summary>
        /// 显示通知对话框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="messageKind">通知的消息类别。</param>
        public virtual void ShowNotify(string message, MessageBoxKind messageKind)
        {
            ShowNotify(message, messageKind, Target.Top);
        }

        /// <summary>
        /// 显示通知对话框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="messageKind">通知的消息类别。</param>
        /// <param name="target"></param>
        public virtual void ShowNotify(string message, MessageBoxKind messageKind, Target target)
        {
            Notify n = new Notify();
            n.Target = target;
            n.Message = message;
            n.MessageBoxKind = messageKind;
            n.PositionX = Position.Center;
            n.PositionY = Position.Top;
            n.DisplayMilliseconds = 3000;
            n.ShowHeader = false;

            n.Show();
        }
    }
}