$mid = @'
                    <StackPanel x:Name="TabClean" Visibility="Collapsed">
                        <TextBlock Text="Глубокая очистка мусора" FontSize="22" FontWeight="Bold" Foreground="White" Margin="0,0,0,14"/>
                        <Border Background="#131022" BorderBrush="#2D2352" BorderThickness="1" CornerRadius="12" Padding="16" Margin="0,0,0,14">
                            <StackPanel>
                                <CheckBox x:Name="ChkUserTemp" Content="Временные файлы пользователя (%TEMP%)" IsChecked="True"/>
                                <CheckBox x:Name="ChkWinTemp" Content="Системный кэш Windows (Temp и Prefetch)" IsChecked="True"/>
                                <CheckBox x:Name="ChkWinUpdate" Content="Кэш старых обновлений Windows" IsChecked="True"/>
                                <CheckBox x:Name="ChkBrowserCache" Content="Кэш браузеров (Chrome / Edge / Яндекс) и Discord" IsChecked="False"/>
                                <CheckBox x:Name="ChkRecycleBin" Content="Очистить Корзину Windows" IsChecked="True"/>
                            </StackPanel>
                        </Border>
                        <Button Content="🧹  Запустить очистку выбранного" Style="{StaticResource ActBtn}" Click="BtnDeepClean_Click"/>
                        <Button Content="💽  Отключить файл гибернации (освободит 4–16 ГБ)" Style="{StaticResource ActBtn}" Click="BtnDisableHibernate_Click"/>
                    </StackPanel>

                    <StackPanel x:Name="TabUwp" Visibility="Collapsed">
                        <TextBlock Text="Удаление встроенных UWP-приложений" FontSize="22" FontWeight="Bold" Foreground="White" Margin="0,0,0,14"/>
                        <Border Background="#131022" BorderBrush="#2D2352" BorderThickness="1" CornerRadius="12" Padding="16" Margin="0,0,0,14">
                            <StackPanel x:Name="UwpListPanel">
                                <CheckBox Content="🎮 Сервисы и панель Xbox" Tag="*xbox*" IsChecked="True"/>
                                <CheckBox Content="🌦️ Погода и Новости (Bing)" Tag="*bing*" IsChecked="True"/>
                                <CheckBox Content="🎬 Кино и ТВ / Музыка Groove" Tag="*zune*" IsChecked="True"/>
                                <CheckBox Content="☁️ Облако OneDrive (UWP)" Tag="*OneDrive*" IsChecked="False"/>
                                <CheckBox Content="🗣️ Голосовой помощник Cortana" Tag="*549981C3F5F10*" IsChecked="True"/>
                                <CheckBox Content="📞 Ваш телефон" Tag="*YourPhone*" IsChecked="False"/>
                                <CheckBox Content="🗺️ Карты Windows" Tag="*WindowsMaps*" IsChecked="True"/>
                                <CheckBox Content="📹 Skype" Tag="*SkypeApp*" IsChecked="True"/>
                                <CheckBox Content="🃏 Игры Microsoft Solitaire" Tag="*solitairecollection*" IsChecked="True"/>
                                <CheckBox Content="🎨 Paint 3D и 3D Viewer" Tag="*3d*" IsChecked="True"/>
                            </StackPanel>
                        </Border>
                        <Button Content="🗑️  Удалить выбранные приложения" Style="{StaticResource ActBtn}" Click="BtnRemoveUwp_Click"/>
                    </StackPanel>

                    <StackPanel x:Name="TabTweaks" Visibility="Collapsed">
                        <TextBlock Text="Твики реестра и буст ПК" FontSize="22" FontWeight="Bold" Foreground="White" Margin="0,0,0,14"/>
                        <Button Content="⚡  Режим наилучшего быстродействия (убрать анимации)" Style="{StaticResource ActBtn}" Click="BtnBoostVisuals_Click"/>
                        <Button Content="🔋  Запретить UWP-приложениям работать в фоне" Style="{StaticResource ActBtn}" Click="BtnDisableBgApps_Click"/>
                        <Button Content="🎮  Отключить Game DVR (запись экрана Xbox)" Style="{StaticResource ActBtn}" Click="BtnDisableGameDvr_Click"/>
                        <Button Content="🏎️  Схема питания «Максимальная производительность»" Style="{StaticResource ActBtn}" Click="BtnUltimatePower_Click"/>
                        <Button Content="🛡️  Отключить телеметрию Windows" Style="{StaticResource ActBtn}" Click="BtnDisableTelemetry_Click"/>
                        <Button Content="👁️  Показать расширения файлов и скрытые папки" Style="{StaticResource ActBtn}" Click="BtnShowExtensions_Click"/>
'@

$x = Get-Content 'MainWindow.xaml' -Raw -Encoding UTF8
$x = $x -replace '(<Button[^<]+BtnFlushDns_Click[^>]+/>)', "$mid`r`n`$1"
Set-Content 'MainWindow.xaml' $x -Encoding UTF8


$cs = Get-Content 'MainWindow.xaml.cs' -Raw -Encoding UTF8
$cs = $cs -replace 'List\s*cmds\s*=\s*new\s*List\(\);', 'var cmds = new System.Collections.ArrayList();'
$cs = $cs -replace 'string\.Join\("; ", cmds\)', 'string.Join("; ", cmds.ToArray())'
Set-Content 'MainWindow.xaml.cs' $cs -Encoding UTF8