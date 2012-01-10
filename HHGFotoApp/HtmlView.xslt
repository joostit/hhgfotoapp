<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl"
>
  <xsl:output method="html" indent="yes"
  doctype-system="http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd"
  doctype-public="-//W3C//DTD XHTML 1.0 Transitional//EN" />

  <xsl:template match="/">

    <STYLE TYPE="text/css">
      <!--
P { text-indent: 2em; }
-->
    </STYLE>
    
    <html>

     
      
      <body>
        <h1>HHG Foto Archief</h1>
        <xsl:for-each select="Archive/Years/ArchivedYear">
          <h2>
            Jaar: <xsl:value-of select="@Year"/>
          </h2>

          <xsl:for-each select ="Groups/ArchivedGroup">
            <h3>
              <xsl:value-of select="@GroupName"/>
            </h3>

            <xsl:for-each select="Activities/ArchivedActivity">
              <b>
                <xsl:value-of select="@ActivityName"/>
              </b> ( <xsl:call-template name="FormatDate">
                <xsl:with-param name="DateTime" select="@Date"/>
              </xsl:call-template> )
              <xsl:if test="not(Albums/ArchivedAlbum[IsRootAlbum = 'true'])">
                <br/>
              </xsl:if>
              
              <xsl:for-each select="Albums/ArchivedAlbum[IsRootAlbum = 'true']">
                <i>(<xsl:value-of select="ItemCount"/> foto's) </i><br/>
              </xsl:for-each>
              <xsl:for-each select="Albums/ArchivedAlbum[IsRootAlbum = 'false']">
                &#8594;  SubAlbum: <xsl:value-of select="@AlbumName"/>
                <i> (<xsl:value-of select="ItemCount"/> foto's)  </i><br/>
              </xsl:for-each>
              
                <!--
                <xsl:choose>
                  <xsl:when test="IsRootAlbum = 'true'">
                    (<xsl:value-of select="ItemCount"/> foto's) <br/>
                  </xsl:when>
                  <xsl:otherwise>
                   &#8594;  Album: <xsl:value-of select="@AlbumName"/> (<xsl:value-of select="ItemCount"/> foto's)  <br/>
                  </xsl:otherwise>
                </xsl:choose>
-->

              

            </xsl:for-each>

          </xsl:for-each>
          
          
          <br/>
          </xsl:for-each>
      </body>
    </html>
  </xsl:template>


  <xsl:template name="FormatDate">

    <xsl:param name="DateTime" />
    <xsl:variable name="date">
      <xsl:value-of select="substring-before($DateTime,'T')" />
    </xsl:variable>

    <xsl:if test="string-length($date) != 10">
      <xsl:value-of select="$DateTime"/>
    </xsl:if>
    <xsl:if test="string-length($date) = 10">
      <xsl:value-of select="$date"/>
    </xsl:if>
  </xsl:template>

</xsl:stylesheet>
