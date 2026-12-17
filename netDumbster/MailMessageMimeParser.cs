// Copyright (c) 2009 snarum, (http://mimeparser.codeplex.com/)
// All rights reserved.
// Modified by Carlos Mendible

namespace netDumbster.smtp;

public static class MailMessageMimeParser
{
    public static MailMessage ParseMessage(string mimeMail)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(mimeMail));

        // MimeKit 5 copies the MIME part content into memory by default (MimeContentStorage.Memory),
        // and ConvertToMailMessage copies everything it needs, so the message can be disposed afterwards.
        using var mimeMessage = MimeMessage.Load(stream);

        return mimeMessage.ConvertToMailMessage();
    }

    public static MailMessage ParseMessage(StringReader mimeMail)
    {
        return ParseMessage(mimeMail.ReadToEnd());
    }
}
