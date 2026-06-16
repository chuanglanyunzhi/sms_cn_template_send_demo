package send;

import com.alibaba.fastjson.JSONObject;
import org.apache.commons.codec.digest.DigestUtils;
import org.apache.commons.codec.digest.HmacUtils;

import java.io.*;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.util.*;

public class SmsClient {

    // 账号信息（建议后续通过配置或环境变量注入）
    private static final String ACCOUNT = "M122343";
    private static final String PASSWORD = "******";
    private static final String SEND_URL = "https://smssh.253.com/msg/sms/v2/tpl/send";

    public static void main(String[] args) {
        try {
            String timestamp = String.valueOf(System.currentTimeMillis() / 1000);
            String nonce = UUID.randomUUID().toString().replace("-", "");

            // 构建模板参数
            List<Map<String, String>> templateParams = assembleTemplateParams();
            String templateParamJson = JSONObject.toJSONString(templateParams);

            // 构建请求参数
            Map<String, Object> requestMap = new HashMap<>();
            requestMap.put("account", ACCOUNT);
            requestMap.put("timestamp", timestamp);
            requestMap.put("nonce", nonce);
            requestMap.put("phoneNumbers", "15200000000,15100000000");
            requestMap.put("templateId", "1021143438");
            requestMap.put("templateParamJson", templateParamJson);
            requestMap.put("signature", "【222】");
            requestMap.put("report", "true");
            requestMap.put("callbackUrl", "");
            requestMap.put("uid", "test_001");
            requestMap.put("extend", "01");

            String jsonBody = JSONObject.toJSONString(requestMap);

            // 生成签名
            String md5Password = DigestUtils.md5Hex(PASSWORD);
            String signature = makeSignature(md5Password, timestamp, nonce);

            // 发送请求
            String response = sendSmsByPost(SEND_URL, jsonBody, signature);
            System.out.println("响应结果：" + response);

        } catch (Exception e) {
            e.printStackTrace();
        }
    }

    private static List<Map<String, String>> assembleTemplateParams() {
        List<Map<String, String>> list = new ArrayList<>();

        Map<String, String> map1 = new HashMap<>();
        map1.put("param1", "张1");
        map1.put("param2", "张2");

        Map<String, String> map2 = new HashMap<>();
        map2.put("param1", "李1");
        map2.put("param2", "李2");

        list.add(map1);
        list.add(map2);

        return list;
    }

    public static String sendSmsByPost(String path, String postContent, String xQAHmacSignature) throws IOException {
        URL url = new URL(path);
        HttpURLConnection conn = (HttpURLConnection) url.openConnection();
        conn.setRequestMethod("POST");
        conn.setConnectTimeout(10000);
        conn.setReadTimeout(10000);
        conn.setDoOutput(true);
        conn.setDoInput(true);
        conn.setRequestProperty("Content-Type", "application/json; charset=UTF-8");
        conn.setRequestProperty("X-QA-Hmac-Signature", xQAHmacSignature);

        try (OutputStream os = conn.getOutputStream()) {
            os.write(postContent.getBytes(StandardCharsets.UTF_8));
            os.flush();
        }

        int code = conn.getResponseCode();
        if (code != HttpURLConnection.HTTP_OK) {
            throw new IOException("HTTP 请求失败，状态码：" + code);
        }

        try (BufferedReader br = new BufferedReader(new InputStreamReader(conn.getInputStream(), StandardCharsets.UTF_8))) {
            StringBuilder sb = new StringBuilder();
            String line;
            while ((line = br.readLine()) != null) {
                sb.append(line);
            }
            return sb.toString();
        }
    }

    public static String makeSignature(String md5Password, String timestamp, String nonce) {
        String str = generateStr(md5Password, timestamp, nonce);
        return HmacUtils.hmacSha256Hex(md5Password, str.replaceAll("\\s+", ""));
    }

    private static String generateStr(String md5Password, String timestamp, String nonce) {
        String[] array = new String[]{md5Password, timestamp, nonce};
        Arrays.sort(array);
        StringBuilder sb = new StringBuilder();
        for (String s : array) {
            sb.append(s);
        }
        return sb.toString();
    }
}
