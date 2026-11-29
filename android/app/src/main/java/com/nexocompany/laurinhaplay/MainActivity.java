package com.nexocompany.laurinhaplay;
import android.app.Activity;
import android.os.Bundle;
import android.webkit.*;
import android.view.WindowManager;
import android.content.Intent;
import android.net.Uri;
import android.content.ActivityNotFoundException;
public class MainActivity extends Activity {
 private WebView web; private ValueCallback<Uri[]> pending;
 @Override public void onCreate(Bundle state){super.onCreate(state);getWindow().addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON);web=new WebView(this);setContentView(web);
 WebSettings s=web.getSettings();s.setJavaScriptEnabled(true);s.setDomStorageEnabled(true);s.setAllowFileAccess(false);s.setAllowContentAccess(true);s.setAllowFileAccessFromFileURLs(false);s.setAllowUniversalAccessFromFileURLs(false);s.setMixedContentMode(WebSettings.MIXED_CONTENT_NEVER_ALLOW);
 web.setWebViewClient(new WebViewClient(){@Override public boolean shouldOverrideUrlLoading(WebView v,WebResourceRequest r){return !"https://app.local".equals(r.getUrl().getScheme()+"://"+r.getUrl().getHost());} @Override public WebResourceResponse shouldInterceptRequest(WebView v,WebResourceRequest r){if("app.local".equals(r.getUrl().getHost())&&"/index.html".equals(r.getUrl().getPath()))try{return new WebResourceResponse("text/html","UTF-8",getAssets().open("index.html"));}catch(Exception e){}return new WebResourceResponse("text/plain","UTF-8",new java.io.ByteArrayInputStream(new byte[0]));}});
 web.setWebChromeClient(new WebChromeClient(){@Override public boolean onShowFileChooser(WebView v,ValueCallback<Uri[]> cb,FileChooserParams p){if(pending!=null)pending.onReceiveValue(null);pending=cb;try{Intent i=new Intent(Intent.ACTION_OPEN_DOCUMENT);i.setType("image/*");i.addCategory(Intent.CATEGORY_OPENABLE);startActivityForResult(i,71);return true;}catch(ActivityNotFoundException e){pending=null;cb.onReceiveValue(null);return true;}}});web.loadUrl("https://app.local/index.html");}
 @Override protected void onActivityResult(int r,int c,Intent data){super.onActivityResult(r,c,data);if(r==71&&pending!=null){pending.onReceiveValue(c==RESULT_OK&&data!=null&&data.getData()!=null?new Uri[]{data.getData()}:null);pending=null;}}
 @Override protected void onPause(){super.onPause();web.onPause();} @Override protected void onResume(){super.onResume();web.onResume();} @Override protected void onDestroy(){web.destroy();super.onDestroy();}
 @Override public void onBackPressed(){web.evaluateJavascript("(function(){try{if(typeof extraScreen!==\x27undefined\x27&&getComputedStyle(extraScreen).display!==\x27none\x27)return true;return false}catch(e){return false}})()", result->{if("true".equals(result)){new android.app.AlertDialog.Builder(this).setTitle("Voltar aos jogos?").setMessage("O progresso não salvo da partida poderá ser perdido.").setNegativeButton("Continuar jogando",null).setPositiveButton("Voltar",(d,w)->web.evaluateJavascript("try{extraClose()}catch(e){}",null)).show();}else{new android.app.AlertDialog.Builder(this).setTitle("Sair da Vila Encantada?").setNegativeButton("Continuar",null).setPositiveButton("Sair",(d,w)->finish()).show();}});}
}
