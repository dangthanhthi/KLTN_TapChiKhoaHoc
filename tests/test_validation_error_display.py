import asyncio
import os
import sys
from playwright.async_api import async_playwright

if hasattr(sys.stdout, 'reconfigure'):
    sys.stdout.reconfigure(encoding='utf-8')

ARTIFACT_DIR = r"C:\Users\MSIIIIII\.gemini\antigravity\brain\2d768ef8-fc1d-49c3-94fc-8635ba4a8e61"

async def test_validation_error_display():
    print("=== Báº®T Äáº¦U KIá»‚M THá»¬ GIAO DIá»†N HIá»‚N THá» Cáº¢NH BĂO Lá»–I (HALLMARK ANTI-AI-SLOP) ===")
    async with async_playwright() as p:
        browser = await p.chromium.launch(channel="msedge", headless=True)
        context = await browser.new_context(viewport={"width": 1280, "height": 900})
        page = await context.new_page()

        # 1. Truy cáº­p trang Ä‘Äƒng kĂ½
        await page.goto("http://localhost:8088/register.html", wait_until="networkidle")
        await page.evaluate("() => { sessionStorage.clear(); localStorage.clear(); }")
        await page.reload(wait_until="networkidle")

        print("1. Kiá»ƒm tra ban Ä‘áº§u: Banner cáº£nh bĂ¡o lá»—i vĂ  viá»n Ä‘á» pháº£i áº©n")
        summary_box = page.locator("#register-error-summary-box")
        assert not await summary_box.is_visible(), "Lá»—i: Summary box khĂ´ng Ä‘Æ°á»£c hiá»ƒn thá»‹ khi vá»«a má»Ÿ trang"

        # 2. Nháº¥n submit khi chÆ°a Ä‘iá»n thĂ´ng tin -> Pháº£i hiá»ƒn thá»‹ lá»—i trá»±c quan Ä‘a trÆ°á»ng
        print("2. Thá»­ submit form trá»‘ng -> Kiá»ƒm tra gom cá»¥m lá»—i vĂ  hiá»ƒn thá»‹ trá»±c quan")
        await page.click('button[type="submit"]')
        await page.wait_for_timeout(500)

        # Kiá»ƒm tra Summary Box hiá»ƒn thá»‹
        assert await summary_box.is_visible(), "Lá»—i: Summary box pháº£i hiá»ƒn thá»‹ khi cĂ³ lá»—i validation"
        summary_text = await summary_box.inner_text()
        print(f"Summary Box text:\n{summary_text}")
        assert "Vui lĂ²ng kiá»ƒm tra vĂ  sá»­a láº¡i cĂ¡c má»¥c sau Ä‘Ă¢y" in summary_text
        assert "â€¢" not in summary_text and "*" not in summary_text, "Lá»—i Hallmark: KhĂ´ng Ä‘Æ°á»£c dĂ¹ng bullet points!"
        assert "1." in summary_text and "2." in summary_text, "Lá»—i: Danh sĂ¡ch pháº£i Ä‘Æ°á»£c Ä‘Ă¡nh sá»‘ thá»© tá»± 1, 2, ..."

        # Kiá»ƒm tra cĂ¡c trÆ°á»ng bá»‹ lá»—i cĂ³ class .input-has-error vĂ  inline message
        ho_dem_input = page.locator("#regHoDem")
        ho_dem_error = page.locator("#regHoDemError")
        assert "input-has-error" in (await ho_dem_input.get_attribute("class") or "")
        assert await ho_dem_error.is_visible()
        print(f"regHoDemError text: {await ho_dem_error.inner_text()}")

        # 3. Äiá»n thĂ´ng tin theo Ä‘Ăºng ká»‹ch báº£n cá»§a ngÆ°á»i dĂ¹ng (screenshot media_1790488146167.png):
        # Sá»‘ Ä‘iá»‡n thoáº¡i 9 chá»¯ sá»‘: '123456789'
        print("3. Äiá»n dá»¯ liá»‡u theo ká»‹ch báº£n ngÆ°á»i dĂ¹ng (SÄT 9 sá»‘: 123456789)")
        await page.fill("#regHoDem", "Äáº·ng")
        await page.fill("#regTen", "ThĂ nh Thi")
        await page.select_option("#regHocVi", "Cá»­ nhĂ¢n")
        await page.select_option("#regHocHam", "KhĂ´ng")
        await page.select_option("#regQuocGia", "Vietnam")
        await page.fill("#regSoDienThoai", "123456789")
        await page.fill("#regDonVi", "Khoa CNTT - Äáº¡i há»c CĂ´ng ThÆ°Æ¡ng TP.HCM")
        await page.fill("#regEmail", "test.author@example.invalid")
        await page.fill("#regTenDangNhap", "dangthanhthi1005")
        await page.fill("#regPassword", "FixturePass#2026!")
        await page.fill("#regConfirmPassword", "FixturePass#2026!")
        await page.check("#regTerms")

        # Submit form
        await page.click('button[type="submit"]')
        await page.wait_for_timeout(500)

        # Kiá»ƒm tra: Chá»‰ cĂ²n lá»—i Sá»‘ Ä‘iá»‡n thoáº¡i
        assert await summary_box.is_visible()
        sdt_input = page.locator("#regSoDienThoai")
        sdt_error = page.locator("#regSoDienThoaiError")
        assert "input-has-error" in (await sdt_input.get_attribute("class") or ""), "Lá»—i: regSoDienThoai pháº£i cĂ³ viá»n Ä‘á» input-has-error"
        assert await sdt_error.is_visible(), "Lá»—i: regSoDienThoaiError pháº£i hiá»ƒn thá»‹ ngay dÆ°á»›i Ă´ Ä‘iá»‡n thoáº¡i"
        sdt_err_msg = await sdt_error.inner_text()
        print(f"ThĂ´ng bĂ¡o lá»—i SÄT dÆ°á»›i Ă´ input: '{sdt_err_msg}'")
        assert "Sá»‘ Ä‘iá»‡n thoáº¡i Viá»‡t Nam khĂ´ng há»£p lá»‡" in sdt_err_msg

        # Chá»¥p áº£nh minh chá»©ng lá»—i trá»±c quan theo yĂªu cáº§u ngÆ°á»i dĂ¹ng
        shot_path = os.path.join(ARTIFACT_DIR, "shot_error_indication_visible.png")
        await page.screenshot(path=shot_path, full_page=False)
        print(f"ÄĂ£ chá»¥p áº£nh minh chá»©ng: {shot_path}")

        # 4. Kiá»ƒm tra xĂ³a lá»—i realtime khi ngÆ°á»i dĂ¹ng chá»‰nh sá»­a SÄT
        print("4. Nháº­p láº¡i SÄT há»£p lá»‡ (0989012345) -> Kiá»ƒm tra tá»± Ä‘á»™ng xĂ³a viá»n Ä‘á» vĂ  áº©n lá»—i")
        await page.fill("#regSoDienThoai", "0989012345")
        await page.wait_for_timeout(300)
        assert "input-has-error" not in (await sdt_input.get_attribute("class") or ""), "Lá»—i: Khi sá»­a SÄT Ä‘Ăºng thĂ¬ pháº£i xĂ³a input-has-error"
        assert not await sdt_error.is_visible(), "Lá»—i: Khi sá»­a SÄT Ä‘Ăºng thĂ¬ pháº£i áº©n thĂ´ng bĂ¡o lá»—i"

        # Chá»¥p áº£nh sau khi sá»­a xong
        shot_path_fixed = os.path.join(ARTIFACT_DIR, "shot_error_cleared_on_correction.png")
        await page.screenshot(path=shot_path_fixed, full_page=False)
        print(f"ÄĂ£ chá»¥p áº£nh sau sá»­a lá»—i: {shot_path_fixed}")

        await browser.close()
        print("=== Táº¤T Cáº¢ KIá»‚M THá»¬ HIá»‚N THá» Cáº¢NH BĂO Lá»–I ÄĂƒ Äáº T 100%! ===")

if __name__ == "__main__":
    asyncio.run(test_validation_error_display())
