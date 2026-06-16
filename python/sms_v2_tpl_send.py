import hashlib
import hmac
import json
import time
import uuid
import requests

# 账号信息（建议后续通过配置或环境变量注入）
ACCOUNT = "M122343"
PASSWORD = "******"
SEND_URL = "https://smssh.253.com/msg/sms/v2/tpl/send"

def assemble_template_params():
    """
    构建模板参数
    """
    list_data = []

    map1 = {"param1": "张1", "param2": "张2"}
    map2 = {"param1": "李1", "param2": "李2"}

    list_data.append(map1)
    list_data.append(map2)

    return list_data

def make_signature(md5_password, timestamp, nonce):
    """
    生成签名
    """
    str_data = generate_str(md5_password, timestamp, nonce)
    signature = hmac.new(md5_password.encode('utf-8'), str_data.encode('utf-8'), hashlib.sha256).hexdigest()
    return signature

def generate_str(md5_password, timestamp, nonce):
    """
    拼接签名字符串
    """
    array = [md5_password, timestamp, nonce]
    array.sort()
    return ''.join(array)

def send_sms_by_post(path, post_content, x_qa_hmac_signature):
    """
    发送 HTTP POST 请求
    """
    headers = {
        "Content-Type": "application/json; charset=UTF-8",
        "X-QA-Hmac-Signature": x_qa_hmac_signature
    }

    response = requests.post(path, data=post_content.encode('utf-8'), headers=headers)
    if response.status_code != 200:
        raise Exception(f"HTTP 请求失败，状态码：{response.status_code}")
    return response.text

def main():
    try:
        timestamp = str(int(time.time()))
        nonce = str(uuid.uuid4()).replace("-", "")

        # 构建模板参数
        template_params = assemble_template_params()
        template_param_json = json.dumps(template_params, ensure_ascii=False)

        # 构建请求参数
        request_map = {
            "account": ACCOUNT,
            "timestamp": timestamp,
            "nonce": nonce,
            "phoneNumbers": "15200000000,15100000000",
            "templateId": "1021143438",
            "templateParamJson": template_param_json,
            "signature": "【222】",
            "report": "true",
            "callbackUrl": "",
            "uid": "test_001",
            "extend": "01"
        }

        json_body = json.dumps(request_map, ensure_ascii=False)

        # 生成签名
        md5_password = hashlib.md5(PASSWORD.encode('utf-8')).hexdigest()
        signature = make_signature(md5_password, timestamp, nonce)

        # 发送请求
        response = send_sms_by_post(SEND_URL, json_body, signature)
        print("响应结果：" + response)

    except Exception as e:
        print(e)

if __name__ == "__main__":
    main()
